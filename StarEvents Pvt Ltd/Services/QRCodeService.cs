using QRCoder;
using StarEvents_Pvt_Ltd.Interfaces;
using System.Drawing;
using System.Drawing.Imaging;

namespace StarEvents_Pvt_Ltd.Services
{
    /// <summary>
    /// QR Code Service Implementation
    /// Demonstrates ABSTRACTION - implements IQRCodeService interface
    /// High cohesion - only handles QR code operations
    /// </summary>
    public class QRCodeService : IQRCodeService
    {
        private readonly IWebHostEnvironment _environment;

        // Constructor injection - demonstrates LOOSE COUPLING
        public QRCodeService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public byte[] GenerateQRCode(string data)
        {
            if (string.IsNullOrWhiteSpace(data))
            {
                throw new ArgumentException("QR code data cannot be empty", nameof(data));
            }

            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
                using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
                {
                    byte[] qrCodeImage = qrCode.GetGraphic(20);
                    return qrCodeImage;
                }
            }
        }

        public string SaveQRCodeToFile(string data, string fileName)
        {
            if (string.IsNullOrWhiteSpace(data))
            {
                throw new ArgumentException("QR code data cannot be empty", nameof(data));
            }

            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ArgumentException("File name cannot be empty", nameof(fileName));
            }

            // Generate QR code
            byte[] qrCodeBytes = GenerateQRCode(data);

            // Create directory if it doesn't exist
            string uploadsFolder = Path.Combine(_environment.WebRootPath, "qrcodes");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Save file
            string filePath = Path.Combine(uploadsFolder, fileName);
            File.WriteAllBytes(filePath, qrCodeBytes);

            // Return relative path for web access
            return $"/qrcodes/{fileName}";
        }

        public bool ValidateQRCode(string qrData, string expectedData)
        {
            if (string.IsNullOrWhiteSpace(qrData) || string.IsNullOrWhiteSpace(expectedData))
            {
                return false;
            }

            return qrData.Trim().Equals(expectedData.Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
