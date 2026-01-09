namespace StarEvents_Pvt_Ltd.Interfaces
{
    /// <summary>
    /// QR Code Service Interface - demonstrates ABSTRACTION
    /// Can be implemented with different QR code libraries
    /// </summary>
    public interface IQRCodeService
    {
        /// <summary>
        /// Generates a QR code image as a byte array for the supplied string data.
        /// Implementations decide the image format (PNG, JPEG) and error correction.
        /// </summary>
        byte[] GenerateQRCode(string data);

        /// <summary>
        /// Persists a QR code image for the provided data to the filesystem and returns the saved path.
        /// FileName should be a valid filename; implementation may ensure output folder exists.
        /// </summary>
        string SaveQRCodeToFile(string data, string fileName);

        /// <summary>
        /// Validates that the provided QR code data matches the expected payload.
        /// Used when scanning or verifying tickets at event entrance.
        /// </summary>
        bool ValidateQRCode(string qrData, string expectedData);
    }
}
