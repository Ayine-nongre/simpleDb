namespace simpleDb.Core;

public class PageManager
{
    public const int PageSize = 4096;
    private FileStream fs = null;
    public PageManager(string filePath)
    {
        fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite);
    }

    // Read a page from disk into a byte array
    public byte[] ReadPage(int pageNumber)
    {
        byte[] b = new byte[PageSize];
        if (pageNumber >= GetPageCount()) throw new ArgumentOutOfRangeException("Cannot read out of range");
        fs.Seek((long)pageNumber * PageSize, SeekOrigin.Begin);

        fs.Read(b, 0, PageSize);

        return b;
    }

    // Write a byte array to a page on disk
    public void WritePage(int pageNumber, byte[] data)
    {
        if (data.Length != PageSize) throw new ArgumentException("Cannot write data to disk");

        fs.Seek((long)pageNumber * PageSize, SeekOrigin.Begin);

        fs.Write(data, 0, data.Length);
        fs.Flush(true);
    }

    // Return the total number of pages currently in the file
    public int GetPageCount() => (int)(fs.Length / PageSize);
    
}