using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferConsoleAppDotnetCore.Common
{
    class N01_ACCT
    {
        public string N01_KODAS_SS { get; set; }
        public string N01_PAV { get; set; }
        public string N01_PAV_U { get; set; }
        public decimal N01_LYGIS { get; set; }
        public decimal N01_TIPAS { get; set; }
        public string N01_TEVAS { get; set; }
        public decimal N01_SASK_TIPAS { get; set; }
        public decimal N01_BANK { get; set; }
        public decimal N01_DOK_KONTR { get; set; }
        public string N01_KODAS_VL { get; set; }
        public decimal N01_POZ_DATE { get; set; }
        public DateTime N01_BEG_DATE { get; set; }
        public DateTime N01_END_DATE { get; set; }
        public string N01_ADDUSR { get; set; }
        public string N01_USERIS { get; set; }
        public DateTime N01_R_DATE { get; set; }
        public string N01_KODAS_BT { get; set; }
        public string N01_KODAS_LS { get; set; }
        public string N01_KODAS_LS_2 { get; set; }
        public string N01_KODAS_LS_3 { get; set; }
        public string N01_KODAS_LS_4 { get; set; }
        public string N01_KODAS_CC { get; set; }
    }

    class N01_ACCT_Collection
    {
        public int pagenumber { get; set; }
        public List<N01_ACCT> v_RGI_N01 { get; set; }
    }
}
