/* --------------------------------------------------------------------------------------------------------------------------------------------------------
    Who                                 When                What
----------------------------------------------------------------------------------------------------------------------------------------------------------
    Padmanaban R                        12-MAY-2023         Initial.
--------------------------------------------------------------------------------------------------------------------------------------------------------*/
using System.ComponentModel.DataAnnotations;

namespace DAL_ADS.Models
{
    public class PIIBrowKeyInModel : DtoBaseInModel
    {
        [StringLength(300)]
        public string? BrowPubKey { get; set; }
    }
    public class PIIAPIKeyOutModel
    {
        [StringLength(300)]
        public string? ApiPubKey { get; set; }
    }
}
