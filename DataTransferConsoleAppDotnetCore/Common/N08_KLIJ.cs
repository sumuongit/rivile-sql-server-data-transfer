using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferConsoleAppDotnetCore.Common
{
	class N08_KLIJ
	{
		public string N08_KODAS_KS { get; set; }
		public decimal N08_RUSIS { get; set; }
		public string N08_PVM_KODAS { get; set; }
		public string N08_IM_KODAS { get; set; }
		public string N08_PAV { get; set; }
		public string N08_ADR { get; set; }
		public string N08_KODAS_VS { get; set; }
		public string N08_PASTAS { get; set; }
		public string N08_ATSTOVAS { get; set; }
		public string N08_E_MAIL { get; set; }
		public string N08_FAX_NUM { get; set; }
		public string N08_TEL { get; set; }
		public string N08_MOB_TEL { get; set; }
		public string N08_KODAS_LS_1 { get; set; }
		public string N08_KODAS_LS_2 { get; set; }
		public string N08_KODAS_LS_3 { get; set; }
		public string N08_KODAS_LS_4 { get; set; }
		public decimal N08_TIPAS_PIRK { get; set; }
		public decimal N08_TIPAS_TIEK { get; set; }
		public string N08_KODAS_GS { get; set; }
		public decimal N08_CREDIT_LIM { get; set; }
		public string N08_KODAS_DS { get; set; }
		public decimal N08_DELSPINIGIAI { get; set; }
		public string N08_KODAS_QS { get; set; }
		public string N08_NUOL_GR { get; set; }
		public string N08_KODAS_XS_T { get; set; }
		public string N08_KODAS_XS_P { get; set; }
		public string N08_KODAS_TS_T { get; set; }
		public string N08_KODAS_TS_P { get; set; }
		public DateTime N08_ADD_DATE { get; set; }
		public decimal N08_SUTARTIS { get; set; }
		public decimal N08_KAIN_ABC { get; set; }
		public decimal N08_DIENOS { get; set; }
		public decimal N08_TIEK_DIEN { get; set; }
		public decimal N08_KRED_LIM { get; set; }
		public decimal N08_PRIEDAI { get; set; }
		public string N08_KODAS_IS { get; set; }
		public string N08_KODAS_OS_P { get; set; }
		public string N08_KODAS_OS { get; set; }
		public string N08_KODAS_MS_P { get; set; }
		public string N08_KODAS_MS_T { get; set; }
		public decimal N08_VAL_POZ { get; set; }
		public string N08_KODAS_VL_1 { get; set; }
		public string N08_KODAS_VL_2 { get; set; }
		public string N08_KODAS_VL_3 { get; set; }
		public string N08_KODAS_VL_4 { get; set; }
		public string N08_KODAS_VL_5 { get; set; }
		public string N08_KODAS_VL_6 { get; set; }
		public decimal N08_POZ_DATE { get; set; }
		public DateTime N08_BEG_DATE { get; set; }
		public DateTime N08_END_DATE { get; set; }
		public string N08_ADDUSR { get; set; }
		public string N08_USERIS { get; set; }
		public DateTime N08_R_DATE { get; set; }
		public decimal N08_GER_POZ { get; set; }
		public string N08_KODAS_LS_5 { get; set; }
		public string N08_KODAS_LS_6 { get; set; }
		public string N08_KODAS_LS_7 { get; set; }
		public string N08_KODAS_LS_8 { get; set; }
		public decimal N08_T_LIM_POZ { get; set; }
		public decimal N08_T_KRED_LIM { get; set; }
		public string N08_KODAS_VL_LIM { get; set; }
		public string N08_KAINYNAS { get; set; }
		public decimal N08_AR_REIK_P { get; set; }
		public decimal N08_AR_REIK_T { get; set; }
		public string N08_REZERVAS { get; set; }
		public decimal N08_INTRASTAT { get; set; }
		public decimal N08_WB_KR { get; set; }
		public decimal N08_WB_KR_GR { get; set; }
		public decimal N08_SUMA_WK_LIMIT { get; set; }
		public decimal N08_SUMA_WK { get; set; }
		public string N08_KODAS_VL_U { get; set; }
		public decimal N08_busena { get; set; }
		public decimal N08_tipas { get; set; }
		public decimal N08_pvm_skol_t { get; set; }
		public decimal N08_pvm_skol_p { get; set; }
		public string N08_pastabos { get; set; }
	}

    class N08_KLIJ_Collection
    {        
        public int pagenumber { get; set; }       
        public List<N08_KLIJ> N08 { get; set; }
    }
}
