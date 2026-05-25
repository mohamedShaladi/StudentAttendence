using QRCoder;

namespace StudentAttendence.Application.Services;

public static class LectureQrCodeHelper
{
    public static string ToPayload(int lectureId, Guid qr) => $"{lectureId}:{qr:N}";

    public static string GeneratePngBase64(string payload, int pixelsPerModule = 8)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        var png = new PngByteQRCode(data);
        return Convert.ToBase64String(png.GetGraphic(pixelsPerModule));
    }
}
