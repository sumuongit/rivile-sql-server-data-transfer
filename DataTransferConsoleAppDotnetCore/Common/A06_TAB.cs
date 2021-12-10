using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferConsoleAppDotnetCore.Common
{
    class A06_TAB
    {
		public string A06_KODAS_TB { get; set; }
		public string A06_VARDAS { get; set; }
		public string A06_PAV { get; set; }
		public decimal A06_LYTIS { get; set; }
		public string A06_KODAS_VS { get; set; }
		public string A06_KODAS_MS { get; set; }
		public string A06_KODAS_GS { get; set; }
		public string A06_KODAS_LS_1 { get; set; }
		public string A06_KODAS_LS_2 { get; set; }
		public string A06_KODAS_LS_3 { get; set; }
		public string A06_KODAS_LS_4 { get; set; }
		public string A06_IM_ID { get; set; }
		public string A06_ADR1 { get; set; }
		public string A06_ADR2 { get; set; }
		public string A06_ADR3 { get; set; }
		public string A06_PAS_NR { get; set; }
		public string A06_SOD_NR { get; set; }
		public string A06_APDR_NR { get; set; }
		public string A06_KODAS_IS { get; set; }
		public string A06_KODAS_SS { get; set; }
		public decimal A06_AVANSAS { get; set; }
		public DateTime A06_ZML_NUO { get; set; }
		public DateTime A06_ZML_NUOP { get; set; }
		public DateTime A06_ZML_IKI { get; set; }
		public DateTime A06_ZML_IKIP { get; set; }
		public string A06_PASTABOS { get; set; }
		public string A06_USERIS { get; set; }
		public DateTime A06_R_DATE { get; set; }
		public DateTime A06_GIM_DATA { get; set; }
		public decimal A06_STAZAS { get; set; }
		public decimal A06_SEIMA { get; set; }
		public string A06_KODAS_OS_C { get; set; }
		public string A06_SERIJA { get; set; }
		public string A06_KODAS_SM { get; set; }
		public string A06_REZERVAS { get; set; }
		public string A06_SAVIVALD { get; set; }
		public string A06_SAVIVALD_G { get; set; }
		public string A06_KODAS_4A { get; set; }
		public string A06_KODAS_LS_5 { get; set; }
		public string A06_KODAS_LS_6 { get; set; }
		public string A06_KODAS_LS_7 { get; set; }
		public string A06_KODAS_LS_8 { get; set; }
		public string A06_SALIS { get; set; }
		public string a06_aprasymas1 { get; set; }
		public string a06_aprasymas2 { get; set; }
		public string a06_aprasymas3 { get; set; }
		public string a06_aprasymas4 { get; set; }
		public string a06_aprasymas5 { get; set; }
		public string a06_aprasymas6 { get; set; }
	}

    class A06_TAB_Collection
    {        
        public int pagenumber { get; set; }       
        public List<A06_TAB> v_RGI_A06 { get; set; }
    }
}
