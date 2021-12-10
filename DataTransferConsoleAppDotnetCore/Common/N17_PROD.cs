using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferConsoleAppDotnetCore.Common
{
	class N17_PROD
	{
		public string N17_KODAS_PS { get; set; }
		public decimal N17_TIPAS { get; set; }
		public string N17_KODAS_P1 { get; set; }
		public string N17_KODAS_P2 { get; set; }
		public string N17_KODAS_US { get; set; }
		public string N17_PAV { get; set; }
		public string N17_PAVU { get; set; }
		public string N17_KODAS_KS { get; set; }
		public string N17_KOD_T { get; set; }
		public string N17_KODAS_KS1 { get; set; }
		public string N17_KOD_T1 { get; set; }
		public string N17_KODAS_KS2 { get; set; }
		public string N17_KOD_T2 { get; set; }
		public string N17_KODAS_VS { get; set; }
		public string N17_KODAS_ES { get; set; }
		public decimal N17_UZSIGUL { get; set; }
		public decimal N17_BAZ_KIEKIS { get; set; }
		public decimal N17_ASSEMBLY { get; set; }
		public string N17_KODAS_LS_1 { get; set; }
		public string N17_KODAS_LS_2 { get; set; }
		public string N17_KODAS_LS_3 { get; set; }
		public string N17_KODAS_LS_4 { get; set; }
		public string N17_KODAS_DS { get; set; }
		public string N17_NUOL_GR { get; set; }
		public decimal N17_GALIOJA { get; set; }
		public decimal N17_MOKESTIS { get; set; }
		public decimal N17_TAX { get; set; }
		public string N17_KODAS_KS_G { get; set; }
		public string N17_KODAS_GS { get; set; }
		public decimal N17_INSTR_POZ { get; set; }
		public string N17_INSTR_TIP { get; set; }
		public decimal N17_INSTR_VYK { get; set; }
		public DateTime N17_INSTR_DATE { get; set; }
		public string N17_INSTR_FILE { get; set; }
		public decimal N17_URM_POZ { get; set; }
		public DateTime N17_URM_DATEIN { get; set; }
		public DateTime N17_URM_DATEOU { get; set; }
		public decimal N17_KREPS_POZ { get; set; }
		public string N17_KREPS_KTG { get; set; }
		public decimal N17_KREPS_MIN { get; set; }
		public decimal N17_GARANT_POZ { get; set; }
		public decimal N17_GARANT_MEN { get; set; }
		public string N17_KODAS_KS3 { get; set; }
		public decimal N17_TEMPER_POZ { get; set; }
		public decimal N17_TEMPER_MAX { get; set; }
		public decimal N17_TEMPER_MIN { get; set; }
		public string N17_TEMPER_TXT { get; set; }
		public decimal N17_SERTIF_POZ { get; set; }
		public string N17_KODAS_MS { get; set; }
		public decimal N17_ANTKAINIS { get; set; }
		public decimal N17_MAX_NUOL { get; set; }
		public decimal N17_EX_IM_FRAC { get; set; }
		public decimal N17_G_TIME { get; set; }
		public string N17_KODAS_OS { get; set; }
		public decimal N17_VAZ_LAIK { get; set; }
		public decimal N17_UZS_LAIK { get; set; }
		public decimal N17_PAP_LAIK { get; set; }
		public decimal N17_SAN_COST { get; set; }
		public decimal N17_UZS_COST { get; set; }
		public decimal N17_TRA_COST { get; set; }
		public string N17_MEN_PAV { get; set; }
		public string N17_MUIT_KOD { get; set; }
		public decimal N17_SK_KODAS { get; set; }
		public decimal N17_INTERNET { get; set; }
		public decimal N17_DUM_POZ { get; set; }
		public string N17_DUM_TIP { get; set; }
		public DateTime N17_DUM_D_IN { get; set; }
		public DateTime N17_DUM_D_OUT { get; set; }
		public decimal N17_MUITO_PROC { get; set; }
		public decimal N17_AKCIZO_PROC { get; set; }
		public string N17_PASTABOS { get; set; }
		public decimal N17_POZ_DATE { get; set; }
		public DateTime N17_BEG_DATE { get; set; }
		public DateTime N17_END_DATE { get; set; }
		public string N17_USERIS { get; set; }
		public DateTime N17_R_DATE { get; set; }
		public DateTime N17_ADD_DATE { get; set; }
		public string N17_ADDUSR { get; set; }
		public decimal N17_MIN_VISO { get; set; }
		public string N17_SERT_POZ { get; set; }
		public string N17_KAT_POZ { get; set; }
		public decimal N17_BROK_POZ { get; set; }
		public string N17_KODAS_PS_G { get; set; }
		public DateTime N17_DATA_BR { get; set; }
		public string N17_KODAS_VS_T { get; set; }
		public string N17_KODAS_MS_A { get; set; }
		public string N17_KODAS_MS_M { get; set; }
		public decimal N17_AR_NAUJA { get; set; }
		public DateTime N17_DATA_NAUJA { get; set; }
		public decimal N17_MIN_ANTK { get; set; }
		public string N17_KODAS_LS_5 { get; set; }
		public string N17_KODAS_LS_6 { get; set; }
		public string N17_KODAS_LS_7 { get; set; }
		public string N17_KODAS_LS_8 { get; set; }
		public decimal N17_MIN_ANTK_UR { get; set; }
		public DateTime N17_MIN_ANTK_UR_D { get; set; }
		public decimal N17_MAX_ANTK { get; set; }
		public decimal N17_SVS_GALIOJA { get; set; }
		public decimal N17_SVS_GALIOJA_D { get; set; }
		public decimal N17_SVS_PARTIJA { get; set; }
		public string N17_PAV_K1 { get; set; }
		public string N17_PAV_K2 { get; set; }
		public string N17_PAV_K3 { get; set; }
	}

	class N17_PROD_Collection
	{
		public int pagenumber { get; set; }
		public List<N17_PROD> N17 { get; set; }
	}
}
