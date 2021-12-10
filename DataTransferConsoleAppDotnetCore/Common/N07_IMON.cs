using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferConsoleAppDotnetCore.Common
{
	class N07_IMON
	{
		public string N07_KODAS_IS { get; set; }
		public string N07_PAV { get; set; }
		public decimal N07_RESURSAS { get; set; }
		public string N07_KODAS_RE { get; set; }
		public string N07_PAD_TIP { get; set; }
		public string N07_PAD_GR1 { get; set; }
		public string N07_PAD_GR2 { get; set; }
		public string N07_EIL1 { get; set; }
		public string N07_EIL2 { get; set; }
		public string N07_EIL3 { get; set; }
		public decimal N07_NUTOLES { get; set; }
		public decimal N07_FIX_POZ { get; set; }
		public decimal N07_PVM_KAIN { get; set; }
		public string N07_IM_ID { get; set; }
		public decimal N07_NUOLAIDOS { get; set; }
		public decimal N07_KAINA_POZ { get; set; }
		public string N07_KODAS_SS { get; set; }
		public decimal N07_POZ_DATE { get; set; }
		public DateTime N07_BEG_DATE { get; set; }
		public DateTime N07_END_DATE { get; set; }
		public string N07_ADDUSR { get; set; }
		public string N07_USERIS { get; set; }
		public DateTime N07_R_DATE { get; set; }
		public string N07_KODAS_VS { get; set; }
		public string N07_KODAS_LS_1 { get; set; }
		public string N07_KODAS_LS_2 { get; set; }
		public string N07_KODAS_LS_3 { get; set; }
		public string N07_KODAS_LS_4 { get; set; }
		public string N07_KODAS_TM { get; set; }
		public string N07_REZERVAS { get; set; }
		public string N07_KODAS_LS_5 { get; set; }
		public string N07_KODAS_LS_6 { get; set; }
		public string N07_KODAS_LS_7 { get; set; }
		public string N07_KODAS_LS_8 { get; set; }
		public string N07_VADOVAS { get; set; }
		public string N07_TELEF { get; set; }
		public string N07_FAX { get; set; }
		public string N07_EIL4 { get; set; }
		public string N07_EIL5 { get; set; }
		public string N07_EIL6 { get; set; }
		public string N07_KODAS_FR_LNF { get; set; }
		public string N07_KODAS_TM_P { get; set; }
		public string N07_KODAS_ZN { get; set; }
		public string n07_gln { get; set; }
	}

    class N07_IMON_Collection
    {        
        public int pagenumber { get; set; }       
        public List<N07_IMON> N07 { get; set; }
    }
}
