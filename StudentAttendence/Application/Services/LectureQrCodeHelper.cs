using QRCoder;

namespace StudentAttendence.Application.Services;

public static class LectureQrCodeHelper
{
    public static string ToPayload(int lectureId, Guid qr) => $"{lectureId}:{qr:N}";

    public static bool TryParsePayload(string payload, out int lectureId, out Guid qr)
    {
        lectureId = 0;
        qr = Guid.Empty;

        if (string.IsNullOrWhiteSpace(payload))
            return false;

        var parts = payload.Trim().Split(':', 2);
        if (parts.Length != 2 || !int.TryParse(parts[0], out lectureId))
            return false;

        return Guid.TryParse(parts[1], out qr);
    }

    public static string GeneratePngBase64(string payload, int pixelsPerModule = 8)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        var png = new PngByteQRCode(data);
        return Convert.ToBase64String(png.GetGraphic(pixelsPerModule));
    }
}
