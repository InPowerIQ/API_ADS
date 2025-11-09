/*------------------------------------------------------------------------------------------------
Who                      			    When                                What 
--------------------------------------------------------------------------------------------------
Vignesh AB                         	    21-MAY-2024                         Initial
------------------------------------------------------------------------------------------------*/

namespace DAL_ADS.Helpers
{
    public class AttachmentByte
    {
        public byte[] BufferedStream(Stream stream)
        {
            byte[] bytes;
            using (var bufferedStream = new BufferedStream(stream))
            {
                using var memoryStream = new MemoryStream();
                bufferedStream.CopyTo(memoryStream);
                bytes = memoryStream.ToArray();
            }
            return bytes;
        }
    }
}
