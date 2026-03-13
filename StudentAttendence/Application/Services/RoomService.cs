using Microsoft.EntityFrameworkCore;
using StudentAttendence.Domain.Entities;
using StudentAttendence.Infrastructure.Data;

namespace StudentAttendence.Application.Services;

public class RoomService : IRoomService
{
    private readonly ApplicationDbContext _db;

    public RoomService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<Room>> GetAllAsync()
    {
        return await _db.Rooms.OrderBy(r => r.Name).ToListAsync();
    }

    public async Task<Room?> GetByIdAsync(int id)
    {
        return await _db.Rooms.FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Room> CreateAsync(Room room)
    {
        var existing = await _db.Rooms.AnyAsync(r => r.Name.ToLower() == room.Name.ToLower());
        if (existing)
             throw new InvalidOperationException("يوجد قاعة بنفس الاسم مسبقاً");
            
        _db.Rooms.Add(room);
        await _db.SaveChangesAsync();
        return room;
    }

    public async Task<Room> UpdateAsync(Room room)
    {
        var existing = await _db.Rooms.AnyAsync(r => r.Id != room.Id && r.Name.ToLower() == room.Name.ToLower());
        if (existing)
             throw new InvalidOperationException("يوجد قاعة أخرى بنفس الاسم مسبقاً");

        _db.Rooms.Update(room);
        await _db.SaveChangesAsync();
        return room;
    }

    public async Task DeleteAsync(int id)
    {
        var room = await _db.Rooms.FindAsync(id);
        if (room != null)
        {
            var isUsed = await _db.TermGroupSchedules.AnyAsync(s => s.RoomId == id);
            if (isUsed)
                throw new InvalidOperationException("لا يمكن حذف القاعة لوجود محاضرات مسجلة بها");

            _db.Rooms.Remove(room);
            await _db.SaveChangesAsync();
        }
    }
}
