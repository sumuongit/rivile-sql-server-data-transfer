using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferConsoleAppDotnetCore.Common
{
    class I02_DKH
    {
		public string I02_IMON_ID { get; set; }
		public string I02_KODAS_DH { get; set; }
		public string I02_KODAS_ZS { get; set; }
		public string I02_MODUL_NR { get; set; }
		public string I02_DOK_NR { get; set; }
		public DateTime I02_OP_DATA { get; set; }
		public string I02_OP_APRAS { get; set; }
		public decimal I02_GEN_POZ { get; set; }
		public decimal I02_GEN_KARTAI { get; set; }
		public decimal I02_GEN_DIEN { get; set; }
		public decimal I02_PERKELTA { get; set; }
		public string I02_ADDUSR { get; set; }
		public string I02_USERIS { get; set; }
		public DateTime I02_R_DATE { get; set; }
		public string I02_KODAS_SM { get; set; }
		public string I02_KODAS_LS_1 { get; set; }
		public string I02_KODAS_LS_2 { get; set; }
		public string I02_KODAS_LS_3 { get; set; }
		public string I02_KODAS_LS_4 { get; set; }
		public string I02_KODAS_ZN { get; set; }
	}

    class I02_DKH_Collection
    {        
        public int pagenumber { get; set; }       
        public List<I02_DKH> v_RGI_I02 { get; set; }
    }
}
