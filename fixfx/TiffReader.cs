using BitMiracle.LibTiff.Classic;

class TiffReader
{
    public static void NormalizePhotometric(string filePath, bool minIsWhite = true)
    {
        using (Tiff image = Tiff.Open(filePath, "r+"))
        {
            if (image == null)
            {
                throw new InvalidOperationException("Could not open the TIFF file.");
            }

            FieldValue[]? bitsField = image.GetField(TiffTag.BITSPERSAMPLE);

            if (bitsField == null || bitsField.Length == 0)
            {
                throw new InvalidOperationException("The TIFF file does not contain a BitsPerSample tag.");
            }

            int bitsPerSample = bitsField[0].ToInt();
            if (bitsPerSample != 1)
            {
                throw new InvalidOperationException("The TIFF file is not a 1-bit image.");
            }
            image.SetField(TiffTag.PHOTOMETRIC, minIsWhite ? Photometric.MINISWHITE : Photometric.MINISBLACK);
            if (!image.RewriteDirectory())
            {
                throw new InvalidOperationException("Failed to write the TIFF directory.");
            }   
        }
    }
}