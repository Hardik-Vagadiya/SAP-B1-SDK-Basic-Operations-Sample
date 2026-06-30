using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Basic_Operations
{    
    internal class globals
    {
        public static SAPbobsCOM.Company oCom;
        public static string sErrMsg = null;
        public static int lErrCode = 0;
        public static int lRetCode;

        public static void InitializeCompany()
        {
            try
            {
                oCom = new SAPbobsCOM.Company();
                oCom.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
                oCom.language = SAPbobsCOM.BoSuppLangs.ln_English;
                oCom.CompanyDB = "DbUserName";
                oCom.Server = "Server";
                oCom.SLDServer = "SLD Server";
                oCom.LicenseServer = "License Server";
                oCom.DbUserName = "DB Username";
                oCom.DbPassword = "DB Password";
                oCom.UserName = "SAP Username";
                oCom.Password = "SAP Password";
                oCom.UseTrusted = false;
                int ret = oCom.Connect();
                string ErrMsg = oCom.GetLastErrorDescription();
                int ErrCode = oCom.GetLastErrorCode();
                if(ErrCode != 0)
                {
                    MessageBox.Show(ErrMsg);
                }
                else
                {
                    MessageBox.Show("Conected Successfully!");
                }
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
