/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Theepanraj S                        	22-JAN-2025              		   Initial
                    
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DAL_ADS.Models
{
    public class DtoSendForgotUserIDPasswordInModel
    {
        [StringLength(20)]
        public string? InviteType { get; set; }
        //[StringLength(256)]
        [StringLength(200)]
        public string? UserID { get; set; }
        [StringLength(200)]
        public string? ContactType { get; set; }

        [StringLength(200)]
        public string? ContactInfo { get; set; }

        [StringLength(200)]
        public string? SSNOrStudentID { get; set; }


        [StringLength(200)]
        public string? BirthDate { get; set; }

        [StringLength(200)]
        public string? UrlExpDateTimeZone { get; set; }

        [StringLength(200)]
        public string? RequestingUrl { get; set; }


        [StringLength(200)]
        public string? SelfRegBaseURL { get; set; }
    }
}
