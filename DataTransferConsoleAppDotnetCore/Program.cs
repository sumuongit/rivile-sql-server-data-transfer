using DataTransferConsoleAppDotnetCore.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.Extensions.Configuration;

namespace DataTransferConsoleAppDotnetCore
{
    class Program
    {
        private static void KLP_I44_SKOL_DataTransferFunction(List<I44_SKOL> i44_SKOL_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I44_MODUL");
                dt.Columns.Add("I44_KODAS_OP");
                dt.Columns.Add("I44_EIL_NR");
                dt.Columns.Add("I44_TIPAS");
                dt.Columns.Add("I44_DOK_NR");
                dt.Columns.Add("I44_KODAS_KS");
                dt.Columns.Add("I44_KODAS_MS");
                dt.Columns.Add("I44_KODAS_IS");
                dt.Columns.Add("I44_KODAS_OS");
                dt.Columns.Add("I44_KODAS_OS_C");
                dt.Columns.Add("I44_KODAS_SS");
                dt.Columns.Add("I44_DATA_DOK");
                dt.Columns.Add("I44_DATA_MOK");
                dt.Columns.Add("I44_DATA_DSK");
                dt.Columns.Add("I44_DSK_PROC");
                dt.Columns.Add("I44_SUMA_DB");
                dt.Columns.Add("I44_SUMA_CR");
                dt.Columns.Add("I44_KODAS_VL");
                dt.Columns.Add("I44_SUMA_DB_VL");
                dt.Columns.Add("I44_SUMA_CR_VL");
                dt.Columns.Add("I44_SUMA_PLK");
                dt.Columns.Add("I44_SAVIKAINA");
                dt.Columns.Add("I44_PVM");
                dt.Columns.Add("I44_PASTABOS");
                dt.Columns.Add("I44_ADDUSR");
                dt.Columns.Add("I44_R_DATE");
                dt.Columns.Add("I44_USERIS");
                dt.Columns.Add("I44_KODAS_KT");
                dt.Columns.Add("I44_KODAS_K0");

                foreach (var item in i44_SKOL_Temp)
                {
                    var row = dt.NewRow();

                    row["I44_MODUL"] = item.I44_MODUL;
                    row["I44_KODAS_OP"] = item.I44_KODAS_OP;
                    row["I44_EIL_NR"] = item.I44_EIL_NR;
                    row["I44_TIPAS"] = item.I44_TIPAS;
                    row["I44_DOK_NR"] = item.I44_DOK_NR;
                    row["I44_KODAS_KS"] = item.I44_KODAS_KS;
                    row["I44_KODAS_MS"] = item.I44_KODAS_MS;
                    row["I44_KODAS_IS"] = item.I44_KODAS_IS;
                    row["I44_KODAS_OS"] = item.I44_KODAS_OS;
                    row["I44_KODAS_OS_C"] = item.I44_KODAS_OS_C;
                    row["I44_KODAS_SS"] = item.I44_KODAS_SS;
                    row["I44_DATA_DOK"] = item.I44_DATA_DOK;
                    row["I44_DATA_MOK"] = item.I44_DATA_MOK;
                    row["I44_DATA_DSK"] = item.I44_DATA_DSK;
                    row["I44_DSK_PROC"] = item.I44_DSK_PROC;
                    row["I44_SUMA_DB"] = item.I44_SUMA_DB;
                    row["I44_SUMA_CR"] = item.I44_SUMA_CR;
                    row["I44_KODAS_VL"] = item.I44_KODAS_VL;
                    row["I44_SUMA_DB_VL"] = item.I44_SUMA_DB_VL;
                    row["I44_SUMA_CR_VL"] = item.I44_SUMA_CR_VL;
                    row["I44_SUMA_PLK"] = item.I44_SUMA_PLK;
                    row["I44_SAVIKAINA"] = item.I44_SAVIKAINA;
                    row["I44_PVM"] = item.I44_PVM;
                    row["I44_PASTABOS"] = item.I44_PASTABOS;
                    row["I44_ADDUSR"] = item.I44_ADDUSR;
                    row["I44_R_DATE"] = item.I44_R_DATE;
                    row["I44_USERIS"] = item.I44_USERIS;
                    row["I44_KODAS_KT"] = item.I44_KODAS_KT;
                    row["I44_KODAS_K0"] = item.I44_KODAS_K0;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[I44_SKOL]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_I44_SKOL_DataTransferFunction(List<I44_SKOL> i44_SKOL_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I44_MODUL");
                dt.Columns.Add("I44_KODAS_OP");
                dt.Columns.Add("I44_EIL_NR");
                dt.Columns.Add("I44_TIPAS");
                dt.Columns.Add("I44_DOK_NR");
                dt.Columns.Add("I44_KODAS_KS");
                dt.Columns.Add("I44_KODAS_MS");
                dt.Columns.Add("I44_KODAS_IS");
                dt.Columns.Add("I44_KODAS_OS");
                dt.Columns.Add("I44_KODAS_OS_C");
                dt.Columns.Add("I44_KODAS_SS");
                dt.Columns.Add("I44_DATA_DOK");
                dt.Columns.Add("I44_DATA_MOK");
                dt.Columns.Add("I44_DATA_DSK");
                dt.Columns.Add("I44_DSK_PROC");
                dt.Columns.Add("I44_SUMA_DB");
                dt.Columns.Add("I44_SUMA_CR");
                dt.Columns.Add("I44_KODAS_VL");
                dt.Columns.Add("I44_SUMA_DB_VL");
                dt.Columns.Add("I44_SUMA_CR_VL");
                dt.Columns.Add("I44_SUMA_PLK");
                dt.Columns.Add("I44_SAVIKAINA");
                dt.Columns.Add("I44_PVM");
                dt.Columns.Add("I44_PASTABOS");
                dt.Columns.Add("I44_ADDUSR");
                dt.Columns.Add("I44_R_DATE");
                dt.Columns.Add("I44_USERIS");
                dt.Columns.Add("I44_KODAS_KT");
                dt.Columns.Add("I44_KODAS_K0");

                foreach (var item in i44_SKOL_Temp)
                {
                    var row = dt.NewRow();

                    row["I44_MODUL"] = item.I44_MODUL;
                    row["I44_KODAS_OP"] = item.I44_KODAS_OP;
                    row["I44_EIL_NR"] = item.I44_EIL_NR;
                    row["I44_TIPAS"] = item.I44_TIPAS;
                    row["I44_DOK_NR"] = item.I44_DOK_NR;
                    row["I44_KODAS_KS"] = item.I44_KODAS_KS;
                    row["I44_KODAS_MS"] = item.I44_KODAS_MS;
                    row["I44_KODAS_IS"] = item.I44_KODAS_IS;
                    row["I44_KODAS_OS"] = item.I44_KODAS_OS;
                    row["I44_KODAS_OS_C"] = item.I44_KODAS_OS_C;
                    row["I44_KODAS_SS"] = item.I44_KODAS_SS;
                    row["I44_DATA_DOK"] = item.I44_DATA_DOK;
                    row["I44_DATA_MOK"] = item.I44_DATA_MOK;
                    row["I44_DATA_DSK"] = item.I44_DATA_DSK;
                    row["I44_DSK_PROC"] = item.I44_DSK_PROC;
                    row["I44_SUMA_DB"] = item.I44_SUMA_DB;
                    row["I44_SUMA_CR"] = item.I44_SUMA_CR;
                    row["I44_KODAS_VL"] = item.I44_KODAS_VL;
                    row["I44_SUMA_DB_VL"] = item.I44_SUMA_DB_VL;
                    row["I44_SUMA_CR_VL"] = item.I44_SUMA_CR_VL;
                    row["I44_SUMA_PLK"] = item.I44_SUMA_PLK;
                    row["I44_SAVIKAINA"] = item.I44_SAVIKAINA;
                    row["I44_PVM"] = item.I44_PVM;
                    row["I44_PASTABOS"] = item.I44_PASTABOS;
                    row["I44_ADDUSR"] = item.I44_ADDUSR;
                    row["I44_R_DATE"] = item.I44_R_DATE;
                    row["I44_USERIS"] = item.I44_USERIS;
                    row["I44_KODAS_KT"] = item.I44_KODAS_KT;
                    row["I44_KODAS_K0"] = item.I44_KODAS_K0;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[I44_SKOL]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static void KLP_N08_KLIJ_DataTransferFunction(List<N08_KLIJ> n08_KLIJ_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("N08_KODAS_KS");
                dt.Columns.Add("N08_RUSIS");
                dt.Columns.Add("N08_PVM_KODAS");
                dt.Columns.Add("N08_IM_KODAS");
                dt.Columns.Add("N08_PAV");
                dt.Columns.Add("N08_ADR");
                dt.Columns.Add("N08_KODAS_VS");
                dt.Columns.Add("N08_PASTAS");
                dt.Columns.Add("N08_ATSTOVAS");
                dt.Columns.Add("N08_E_MAIL");
                dt.Columns.Add("N08_FAX_NUM");
                dt.Columns.Add("N08_TEL");
                dt.Columns.Add("N08_MOB_TEL");
                dt.Columns.Add("N08_KODAS_LS_1");
                dt.Columns.Add("N08_KODAS_LS_2");
                dt.Columns.Add("N08_KODAS_LS_3");
                dt.Columns.Add("N08_KODAS_LS_4");
                dt.Columns.Add("N08_TIPAS_PIRK");
                dt.Columns.Add("N08_TIPAS_TIEK");
                dt.Columns.Add("N08_KODAS_GS");
                dt.Columns.Add("N08_CREDIT_LIM");
                dt.Columns.Add("N08_KODAS_DS");
                dt.Columns.Add("N08_DELSPINIGIAI");
                dt.Columns.Add("N08_KODAS_QS");
                dt.Columns.Add("N08_NUOL_GR");
                dt.Columns.Add("N08_KODAS_XS_T");
                dt.Columns.Add("N08_KODAS_XS_P");
                dt.Columns.Add("N08_KODAS_TS_T");
                dt.Columns.Add("N08_KODAS_TS_P");
                dt.Columns.Add("N08_ADD_DATE");
                dt.Columns.Add("N08_SUTARTIS");
                dt.Columns.Add("N08_KAIN_ABC");
                dt.Columns.Add("N08_DIENOS");
                dt.Columns.Add("N08_TIEK_DIEN");
                dt.Columns.Add("N08_KRED_LIM");
                dt.Columns.Add("N08_PRIEDAI");
                dt.Columns.Add("N08_KODAS_IS");
                dt.Columns.Add("N08_KODAS_OS_P");
                dt.Columns.Add("N08_KODAS_OS");
                dt.Columns.Add("N08_KODAS_MS_P");
                dt.Columns.Add("N08_KODAS_MS_T");
                dt.Columns.Add("N08_VAL_POZ");
                dt.Columns.Add("N08_KODAS_VL_1");
                dt.Columns.Add("N08_KODAS_VL_2");
                dt.Columns.Add("N08_KODAS_VL_3");
                dt.Columns.Add("N08_KODAS_VL_4");
                dt.Columns.Add("N08_KODAS_VL_5");
                dt.Columns.Add("N08_KODAS_VL_6");
                dt.Columns.Add("N08_POZ_DATE");
                dt.Columns.Add("N08_BEG_DATE");
                dt.Columns.Add("N08_END_DATE");
                dt.Columns.Add("N08_ADDUSR");
                dt.Columns.Add("N08_USERIS");
                dt.Columns.Add("N08_R_DATE");
                dt.Columns.Add("N08_GER_POZ");
                dt.Columns.Add("N08_KODAS_LS_5");
                dt.Columns.Add("N08_KODAS_LS_6");
                dt.Columns.Add("N08_KODAS_LS_7");
                dt.Columns.Add("N08_KODAS_LS_8");
                dt.Columns.Add("N08_T_LIM_POZ");
                dt.Columns.Add("N08_T_KRED_LIM");
                dt.Columns.Add("N08_KODAS_VL_LIM");
                dt.Columns.Add("N08_KAINYNAS");
                dt.Columns.Add("N08_AR_REIK_P");
                dt.Columns.Add("N08_AR_REIK_T");
                dt.Columns.Add("N08_REZERVAS");
                dt.Columns.Add("N08_INTRASTAT");
                dt.Columns.Add("N08_WB_KR");
                dt.Columns.Add("N08_WB_KR_GR");
                dt.Columns.Add("N08_SUMA_WK_LIMIT");
                dt.Columns.Add("N08_SUMA_WK");
                dt.Columns.Add("N08_KODAS_VL_U");
                dt.Columns.Add("N08_busena");
                dt.Columns.Add("N08_tipas");
                dt.Columns.Add("N08_pvm_skol_t");
                dt.Columns.Add("N08_pvm_skol_p");
                dt.Columns.Add("N08_pastabos");

                foreach (var item in n08_KLIJ_Temp)
                {
                    var row = dt.NewRow();

                    row["N08_KODAS_KS"] = item.N08_KODAS_KS;
                    row["N08_RUSIS"] = item.N08_RUSIS;
                    row["N08_PVM_KODAS"] = item.N08_PVM_KODAS;
                    row["N08_IM_KODAS"] = item.N08_IM_KODAS;
                    row["N08_PAV"] = item.N08_PAV;
                    row["N08_ADR"] = item.N08_ADR;
                    row["N08_KODAS_VS"] = item.N08_KODAS_VS;
                    row["N08_PASTAS"] = item.N08_PASTAS;
                    row["N08_ATSTOVAS"] = item.N08_ATSTOVAS;
                    row["N08_E_MAIL"] = item.N08_E_MAIL;
                    row["N08_FAX_NUM"] = item.N08_FAX_NUM;
                    row["N08_TEL"] = item.N08_TEL;
                    row["N08_MOB_TEL"] = item.N08_MOB_TEL;
                    row["N08_KODAS_LS_1"] = item.N08_KODAS_LS_1;
                    row["N08_KODAS_LS_2"] = item.N08_KODAS_LS_2;
                    row["N08_KODAS_LS_3"] = item.N08_KODAS_LS_3;
                    row["N08_KODAS_LS_4"] = item.N08_KODAS_LS_4;
                    row["N08_TIPAS_PIRK"] = item.N08_TIPAS_PIRK;
                    row["N08_TIPAS_TIEK"] = item.N08_TIPAS_TIEK;
                    row["N08_KODAS_GS"] = item.N08_KODAS_GS;
                    row["N08_CREDIT_LIM"] = item.N08_CREDIT_LIM;
                    row["N08_KODAS_DS"] = item.N08_KODAS_DS;
                    row["N08_DELSPINIGIAI"] = item.N08_DELSPINIGIAI;
                    row["N08_KODAS_QS"] = item.N08_KODAS_QS;
                    row["N08_NUOL_GR"] = item.N08_NUOL_GR;
                    row["N08_KODAS_XS_T"] = item.N08_KODAS_XS_T;
                    row["N08_KODAS_XS_P"] = item.N08_KODAS_XS_P;
                    row["N08_KODAS_TS_T"] = item.N08_KODAS_TS_T;
                    row["N08_KODAS_TS_P"] = item.N08_KODAS_TS_P;
                    row["N08_ADD_DATE"] = item.N08_ADD_DATE;
                    row["N08_SUTARTIS"] = item.N08_SUTARTIS;
                    row["N08_KAIN_ABC"] = item.N08_KAIN_ABC;
                    row["N08_DIENOS"] = item.N08_DIENOS;
                    row["N08_TIEK_DIEN"] = item.N08_TIEK_DIEN;
                    row["N08_KRED_LIM"] = item.N08_KRED_LIM;
                    row["N08_PRIEDAI"] = item.N08_PRIEDAI;
                    row["N08_KODAS_IS"] = item.N08_KODAS_IS;
                    row["N08_KODAS_OS_P"] = item.N08_KODAS_OS_P;
                    row["N08_KODAS_OS"] = item.N08_KODAS_OS;
                    row["N08_KODAS_MS_P"] = item.N08_KODAS_MS_P;
                    row["N08_KODAS_MS_T"] = item.N08_KODAS_MS_T;
                    row["N08_VAL_POZ"] = item.N08_VAL_POZ;
                    row["N08_KODAS_VL_1"] = item.N08_KODAS_VL_1;
                    row["N08_KODAS_VL_2"] = item.N08_KODAS_VL_2;
                    row["N08_KODAS_VL_3"] = item.N08_KODAS_VL_3;
                    row["N08_KODAS_VL_4"] = item.N08_KODAS_VL_4;
                    row["N08_KODAS_VL_5"] = item.N08_KODAS_VL_5;
                    row["N08_KODAS_VL_6"] = item.N08_KODAS_VL_6;
                    row["N08_POZ_DATE"] = item.N08_POZ_DATE;
                    row["N08_BEG_DATE"] = item.N08_BEG_DATE;
                    row["N08_END_DATE"] = item.N08_END_DATE;
                    row["N08_ADDUSR"] = item.N08_ADDUSR;
                    row["N08_USERIS"] = item.N08_USERIS;
                    row["N08_R_DATE"] = item.N08_R_DATE;
                    row["N08_GER_POZ"] = item.N08_GER_POZ;
                    row["N08_KODAS_LS_5"] = item.N08_KODAS_LS_5;
                    row["N08_KODAS_LS_6"] = item.N08_KODAS_LS_6;
                    row["N08_KODAS_LS_7"] = item.N08_KODAS_LS_7;
                    row["N08_KODAS_LS_8"] = item.N08_KODAS_LS_8;
                    row["N08_T_LIM_POZ"] = item.N08_T_LIM_POZ;
                    row["N08_T_KRED_LIM"] = item.N08_T_KRED_LIM;
                    row["N08_KODAS_VL_LIM"] = item.N08_KODAS_VL_LIM;
                    row["N08_KAINYNAS"] = item.N08_KAINYNAS;
                    row["N08_AR_REIK_P"] = item.N08_AR_REIK_P;
                    row["N08_AR_REIK_T"] = item.N08_AR_REIK_T;
                    row["N08_REZERVAS"] = item.N08_REZERVAS;
                    row["N08_INTRASTAT"] = item.N08_INTRASTAT;
                    row["N08_WB_KR"] = item.N08_WB_KR;
                    row["N08_WB_KR_GR"] = item.N08_WB_KR_GR;
                    row["N08_SUMA_WK_LIMIT"] = item.N08_SUMA_WK_LIMIT;
                    row["N08_SUMA_WK"] = item.N08_SUMA_WK;
                    row["N08_KODAS_VL_U"] = item.N08_KODAS_VL_U;
                    row["N08_busena"] = item.N08_busena;
                    row["N08_tipas"] = item.N08_tipas;
                    row["N08_pvm_skol_t"] = item.N08_pvm_skol_t;
                    row["N08_pvm_skol_p"] = item.N08_pvm_skol_p;
                    row["N08_pastabos"] = item.N08_pastabos;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[N08_KLIJ]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_N08_KLIJ_DataTransferFunction(List<N08_KLIJ> n08_KLIJ_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("N08_KODAS_KS");
                dt.Columns.Add("N08_RUSIS");
                dt.Columns.Add("N08_PVM_KODAS");
                dt.Columns.Add("N08_IM_KODAS");
                dt.Columns.Add("N08_PAV");
                dt.Columns.Add("N08_ADR");
                dt.Columns.Add("N08_KODAS_VS");
                dt.Columns.Add("N08_PASTAS");
                dt.Columns.Add("N08_ATSTOVAS");
                dt.Columns.Add("N08_E_MAIL");
                dt.Columns.Add("N08_FAX_NUM");
                dt.Columns.Add("N08_TEL");
                dt.Columns.Add("N08_MOB_TEL");
                dt.Columns.Add("N08_KODAS_LS_1");
                dt.Columns.Add("N08_KODAS_LS_2");
                dt.Columns.Add("N08_KODAS_LS_3");
                dt.Columns.Add("N08_KODAS_LS_4");
                dt.Columns.Add("N08_TIPAS_PIRK");
                dt.Columns.Add("N08_TIPAS_TIEK");
                dt.Columns.Add("N08_KODAS_GS");
                dt.Columns.Add("N08_CREDIT_LIM");
                dt.Columns.Add("N08_KODAS_DS");
                dt.Columns.Add("N08_DELSPINIGIAI");
                dt.Columns.Add("N08_KODAS_QS");
                dt.Columns.Add("N08_NUOL_GR");
                dt.Columns.Add("N08_KODAS_XS_T");
                dt.Columns.Add("N08_KODAS_XS_P");
                dt.Columns.Add("N08_KODAS_TS_T");
                dt.Columns.Add("N08_KODAS_TS_P");
                dt.Columns.Add("N08_ADD_DATE");
                dt.Columns.Add("N08_SUTARTIS");
                dt.Columns.Add("N08_KAIN_ABC");
                dt.Columns.Add("N08_DIENOS");
                dt.Columns.Add("N08_TIEK_DIEN");
                dt.Columns.Add("N08_KRED_LIM");
                dt.Columns.Add("N08_PRIEDAI");
                dt.Columns.Add("N08_KODAS_IS");
                dt.Columns.Add("N08_KODAS_OS_P");
                dt.Columns.Add("N08_KODAS_OS");
                dt.Columns.Add("N08_KODAS_MS_P");
                dt.Columns.Add("N08_KODAS_MS_T");
                dt.Columns.Add("N08_VAL_POZ");
                dt.Columns.Add("N08_KODAS_VL_1");
                dt.Columns.Add("N08_KODAS_VL_2");
                dt.Columns.Add("N08_KODAS_VL_3");
                dt.Columns.Add("N08_KODAS_VL_4");
                dt.Columns.Add("N08_KODAS_VL_5");
                dt.Columns.Add("N08_KODAS_VL_6");
                dt.Columns.Add("N08_POZ_DATE");
                dt.Columns.Add("N08_BEG_DATE");
                dt.Columns.Add("N08_END_DATE");
                dt.Columns.Add("N08_ADDUSR");
                dt.Columns.Add("N08_USERIS");
                dt.Columns.Add("N08_R_DATE");
                dt.Columns.Add("N08_GER_POZ");
                dt.Columns.Add("N08_KODAS_LS_5");
                dt.Columns.Add("N08_KODAS_LS_6");
                dt.Columns.Add("N08_KODAS_LS_7");
                dt.Columns.Add("N08_KODAS_LS_8");
                dt.Columns.Add("N08_T_LIM_POZ");
                dt.Columns.Add("N08_T_KRED_LIM");
                dt.Columns.Add("N08_KODAS_VL_LIM");
                dt.Columns.Add("N08_KAINYNAS");
                dt.Columns.Add("N08_AR_REIK_P");
                dt.Columns.Add("N08_AR_REIK_T");
                dt.Columns.Add("N08_REZERVAS");
                dt.Columns.Add("N08_INTRASTAT");
                dt.Columns.Add("N08_WB_KR");
                dt.Columns.Add("N08_WB_KR_GR");
                dt.Columns.Add("N08_SUMA_WK_LIMIT");
                dt.Columns.Add("N08_SUMA_WK");
                dt.Columns.Add("N08_KODAS_VL_U");
                dt.Columns.Add("N08_busena");
                dt.Columns.Add("N08_tipas");
                dt.Columns.Add("N08_pvm_skol_t");
                dt.Columns.Add("N08_pvm_skol_p");
                dt.Columns.Add("N08_pastabos");

                foreach (var item in n08_KLIJ_Temp)
                {
                    var row = dt.NewRow();

                    row["N08_KODAS_KS"] = item.N08_KODAS_KS;
                    row["N08_RUSIS"] = item.N08_RUSIS;
                    row["N08_PVM_KODAS"] = item.N08_PVM_KODAS;
                    row["N08_IM_KODAS"] = item.N08_IM_KODAS;
                    row["N08_PAV"] = item.N08_PAV;
                    row["N08_ADR"] = item.N08_ADR;
                    row["N08_KODAS_VS"] = item.N08_KODAS_VS;
                    row["N08_PASTAS"] = item.N08_PASTAS;
                    row["N08_ATSTOVAS"] = item.N08_ATSTOVAS;
                    row["N08_E_MAIL"] = item.N08_E_MAIL;
                    row["N08_FAX_NUM"] = item.N08_FAX_NUM;
                    row["N08_TEL"] = item.N08_TEL;
                    row["N08_MOB_TEL"] = item.N08_MOB_TEL;
                    row["N08_KODAS_LS_1"] = item.N08_KODAS_LS_1;
                    row["N08_KODAS_LS_2"] = item.N08_KODAS_LS_2;
                    row["N08_KODAS_LS_3"] = item.N08_KODAS_LS_3;
                    row["N08_KODAS_LS_4"] = item.N08_KODAS_LS_4;
                    row["N08_TIPAS_PIRK"] = item.N08_TIPAS_PIRK;
                    row["N08_TIPAS_TIEK"] = item.N08_TIPAS_TIEK;
                    row["N08_KODAS_GS"] = item.N08_KODAS_GS;
                    row["N08_CREDIT_LIM"] = item.N08_CREDIT_LIM;
                    row["N08_KODAS_DS"] = item.N08_KODAS_DS;
                    row["N08_DELSPINIGIAI"] = item.N08_DELSPINIGIAI;
                    row["N08_KODAS_QS"] = item.N08_KODAS_QS;
                    row["N08_NUOL_GR"] = item.N08_NUOL_GR;
                    row["N08_KODAS_XS_T"] = item.N08_KODAS_XS_T;
                    row["N08_KODAS_XS_P"] = item.N08_KODAS_XS_P;
                    row["N08_KODAS_TS_T"] = item.N08_KODAS_TS_T;
                    row["N08_KODAS_TS_P"] = item.N08_KODAS_TS_P;
                    row["N08_ADD_DATE"] = item.N08_ADD_DATE;
                    row["N08_SUTARTIS"] = item.N08_SUTARTIS;
                    row["N08_KAIN_ABC"] = item.N08_KAIN_ABC;
                    row["N08_DIENOS"] = item.N08_DIENOS;
                    row["N08_TIEK_DIEN"] = item.N08_TIEK_DIEN;
                    row["N08_KRED_LIM"] = item.N08_KRED_LIM;
                    row["N08_PRIEDAI"] = item.N08_PRIEDAI;
                    row["N08_KODAS_IS"] = item.N08_KODAS_IS;
                    row["N08_KODAS_OS_P"] = item.N08_KODAS_OS_P;
                    row["N08_KODAS_OS"] = item.N08_KODAS_OS;
                    row["N08_KODAS_MS_P"] = item.N08_KODAS_MS_P;
                    row["N08_KODAS_MS_T"] = item.N08_KODAS_MS_T;
                    row["N08_VAL_POZ"] = item.N08_VAL_POZ;
                    row["N08_KODAS_VL_1"] = item.N08_KODAS_VL_1;
                    row["N08_KODAS_VL_2"] = item.N08_KODAS_VL_2;
                    row["N08_KODAS_VL_3"] = item.N08_KODAS_VL_3;
                    row["N08_KODAS_VL_4"] = item.N08_KODAS_VL_4;
                    row["N08_KODAS_VL_5"] = item.N08_KODAS_VL_5;
                    row["N08_KODAS_VL_6"] = item.N08_KODAS_VL_6;
                    row["N08_POZ_DATE"] = item.N08_POZ_DATE;
                    row["N08_BEG_DATE"] = item.N08_BEG_DATE;
                    row["N08_END_DATE"] = item.N08_END_DATE;
                    row["N08_ADDUSR"] = item.N08_ADDUSR;
                    row["N08_USERIS"] = item.N08_USERIS;
                    row["N08_R_DATE"] = item.N08_R_DATE;
                    row["N08_GER_POZ"] = item.N08_GER_POZ;
                    row["N08_KODAS_LS_5"] = item.N08_KODAS_LS_5;
                    row["N08_KODAS_LS_6"] = item.N08_KODAS_LS_6;
                    row["N08_KODAS_LS_7"] = item.N08_KODAS_LS_7;
                    row["N08_KODAS_LS_8"] = item.N08_KODAS_LS_8;
                    row["N08_T_LIM_POZ"] = item.N08_T_LIM_POZ;
                    row["N08_T_KRED_LIM"] = item.N08_T_KRED_LIM;
                    row["N08_KODAS_VL_LIM"] = item.N08_KODAS_VL_LIM;
                    row["N08_KAINYNAS"] = item.N08_KAINYNAS;
                    row["N08_AR_REIK_P"] = item.N08_AR_REIK_P;
                    row["N08_AR_REIK_T"] = item.N08_AR_REIK_T;
                    row["N08_REZERVAS"] = item.N08_REZERVAS;
                    row["N08_INTRASTAT"] = item.N08_INTRASTAT;
                    row["N08_WB_KR"] = item.N08_WB_KR;
                    row["N08_WB_KR_GR"] = item.N08_WB_KR_GR;
                    row["N08_SUMA_WK_LIMIT"] = item.N08_SUMA_WK_LIMIT;
                    row["N08_SUMA_WK"] = item.N08_SUMA_WK;
                    row["N08_KODAS_VL_U"] = item.N08_KODAS_VL_U;
                    row["N08_busena"] = item.N08_busena;
                    row["N08_tipas"] = item.N08_tipas;
                    row["N08_pvm_skol_t"] = item.N08_pvm_skol_t;
                    row["N08_pvm_skol_p"] = item.N08_pvm_skol_p;
                    row["N08_pastabos"] = item.N08_pastabos;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[N08_KLIJ]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static void KLP_N07_IMON_DataTransferFunction(List<N07_IMON> n07_IMON_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("N07_KODAS_IS");
                dt.Columns.Add("N07_PAV");
                dt.Columns.Add("N07_RESURSAS");
                dt.Columns.Add("N07_KODAS_RE");
                dt.Columns.Add("N07_PAD_TIP");
                dt.Columns.Add("N07_PAD_GR1");
                dt.Columns.Add("N07_PAD_GR2");
                dt.Columns.Add("N07_EIL1");
                dt.Columns.Add("N07_EIL2");
                dt.Columns.Add("N07_EIL3");
                dt.Columns.Add("N07_NUTOLES");
                dt.Columns.Add("N07_FIX_POZ");
                dt.Columns.Add("N07_PVM_KAIN");
                dt.Columns.Add("N07_IM_ID");
                dt.Columns.Add("N07_NUOLAIDOS");
                dt.Columns.Add("N07_KAINA_POZ");
                dt.Columns.Add("N07_KODAS_SS");
                dt.Columns.Add("N07_POZ_DATE");
                dt.Columns.Add("N07_BEG_DATE");
                dt.Columns.Add("N07_END_DATE");
                dt.Columns.Add("N07_ADDUSR");
                dt.Columns.Add("N07_USERIS");
                dt.Columns.Add("N07_R_DATE");
                dt.Columns.Add("N07_KODAS_VS");
                dt.Columns.Add("N07_KODAS_LS_1");
                dt.Columns.Add("N07_KODAS_LS_2");
                dt.Columns.Add("N07_KODAS_LS_3");
                dt.Columns.Add("N07_KODAS_LS_4");
                dt.Columns.Add("N07_KODAS_TM");
                dt.Columns.Add("N07_REZERVAS");
                dt.Columns.Add("N07_KODAS_LS_5");
                dt.Columns.Add("N07_KODAS_LS_6");
                dt.Columns.Add("N07_KODAS_LS_7");
                dt.Columns.Add("N07_KODAS_LS_8");
                dt.Columns.Add("N07_VADOVAS");
                dt.Columns.Add("N07_TELEF");
                dt.Columns.Add("N07_FAX");
                dt.Columns.Add("N07_EIL4");
                dt.Columns.Add("N07_EIL5");
                dt.Columns.Add("N07_EIL6");
                dt.Columns.Add("N07_KODAS_FR_LNF");
                dt.Columns.Add("N07_KODAS_TM_P");
                dt.Columns.Add("N07_KODAS_ZN");
                dt.Columns.Add("n07_gln");

                foreach (var item in n07_IMON_Temp)
                {
                    var row = dt.NewRow();

                    row["N07_KODAS_IS"] = item.N07_KODAS_IS;
                    row["N07_PAV"] = item.N07_PAV;
                    row["N07_RESURSAS"] = item.N07_RESURSAS;
                    row["N07_KODAS_RE"] = item.N07_KODAS_RE;
                    row["N07_PAD_TIP"] = item.N07_PAD_TIP;
                    row["N07_PAD_GR1"] = item.N07_PAD_GR1;
                    row["N07_PAD_GR2"] = item.N07_PAD_GR2;
                    row["N07_EIL1"] = item.N07_EIL1;
                    row["N07_EIL2"] = item.N07_EIL2;
                    row["N07_EIL3"] = item.N07_EIL3;
                    row["N07_NUTOLES"] = item.N07_NUTOLES;
                    row["N07_FIX_POZ"] = item.N07_FIX_POZ;
                    row["N07_PVM_KAIN"] = item.N07_PVM_KAIN;
                    row["N07_IM_ID"] = item.N07_IM_ID;
                    row["N07_NUOLAIDOS"] = item.N07_NUOLAIDOS;
                    row["N07_KAINA_POZ"] = item.N07_KAINA_POZ;
                    row["N07_KODAS_SS"] = item.N07_KODAS_SS;
                    row["N07_POZ_DATE"] = item.N07_POZ_DATE;
                    row["N07_BEG_DATE"] = item.N07_BEG_DATE;
                    row["N07_END_DATE"] = item.N07_END_DATE;
                    row["N07_ADDUSR"] = item.N07_ADDUSR;
                    row["N07_USERIS"] = item.N07_USERIS;
                    row["N07_R_DATE"] = item.N07_R_DATE;
                    row["N07_KODAS_VS"] = item.N07_KODAS_VS;
                    row["N07_KODAS_LS_1"] = item.N07_KODAS_LS_1;
                    row["N07_KODAS_LS_2"] = item.N07_KODAS_LS_2;
                    row["N07_KODAS_LS_3"] = item.N07_KODAS_LS_3;
                    row["N07_KODAS_LS_4"] = item.N07_KODAS_LS_4;
                    row["N07_KODAS_TM"] = item.N07_KODAS_TM;
                    row["N07_REZERVAS"] = item.N07_REZERVAS;
                    row["N07_KODAS_LS_5"] = item.N07_KODAS_LS_5;
                    row["N07_KODAS_LS_6"] = item.N07_KODAS_LS_6;
                    row["N07_KODAS_LS_7"] = item.N07_KODAS_LS_7;
                    row["N07_KODAS_LS_8"] = item.N07_KODAS_LS_8;
                    row["N07_VADOVAS"] = item.N07_VADOVAS;
                    row["N07_TELEF"] = item.N07_TELEF;
                    row["N07_FAX"] = item.N07_FAX;
                    row["N07_EIL4"] = item.N07_EIL4;
                    row["N07_EIL5"] = item.N07_EIL5;
                    row["N07_EIL6"] = item.N07_EIL6;
                    row["N07_KODAS_FR_LNF"] = item.N07_KODAS_FR_LNF;
                    row["N07_KODAS_TM_P"] = item.N07_KODAS_TM_P;
                    row["N07_KODAS_ZN"] = item.N07_KODAS_ZN;
                    row["n07_gln"] = item.n07_gln;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[N07_IMON]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_N07_IMON_DataTransferFunction(List<N07_IMON> n07_IMON_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("N07_KODAS_IS");
                dt.Columns.Add("N07_PAV");
                dt.Columns.Add("N07_RESURSAS");
                dt.Columns.Add("N07_KODAS_RE");
                dt.Columns.Add("N07_PAD_TIP");
                dt.Columns.Add("N07_PAD_GR1");
                dt.Columns.Add("N07_PAD_GR2");
                dt.Columns.Add("N07_EIL1");
                dt.Columns.Add("N07_EIL2");
                dt.Columns.Add("N07_EIL3");
                dt.Columns.Add("N07_NUTOLES");
                dt.Columns.Add("N07_FIX_POZ");
                dt.Columns.Add("N07_PVM_KAIN");
                dt.Columns.Add("N07_IM_ID");
                dt.Columns.Add("N07_NUOLAIDOS");
                dt.Columns.Add("N07_KAINA_POZ");
                dt.Columns.Add("N07_KODAS_SS");
                dt.Columns.Add("N07_POZ_DATE");
                dt.Columns.Add("N07_BEG_DATE");
                dt.Columns.Add("N07_END_DATE");
                dt.Columns.Add("N07_ADDUSR");
                dt.Columns.Add("N07_USERIS");
                dt.Columns.Add("N07_R_DATE");
                dt.Columns.Add("N07_KODAS_VS");
                dt.Columns.Add("N07_KODAS_LS_1");
                dt.Columns.Add("N07_KODAS_LS_2");
                dt.Columns.Add("N07_KODAS_LS_3");
                dt.Columns.Add("N07_KODAS_LS_4");
                dt.Columns.Add("N07_KODAS_TM");
                dt.Columns.Add("N07_REZERVAS");
                dt.Columns.Add("N07_KODAS_LS_5");
                dt.Columns.Add("N07_KODAS_LS_6");
                dt.Columns.Add("N07_KODAS_LS_7");
                dt.Columns.Add("N07_KODAS_LS_8");
                dt.Columns.Add("N07_VADOVAS");
                dt.Columns.Add("N07_TELEF");
                dt.Columns.Add("N07_FAX");
                dt.Columns.Add("N07_EIL4");
                dt.Columns.Add("N07_EIL5");
                dt.Columns.Add("N07_EIL6");
                dt.Columns.Add("N07_KODAS_FR_LNF");
                dt.Columns.Add("N07_KODAS_TM_P");
                dt.Columns.Add("N07_KODAS_ZN");
                dt.Columns.Add("n07_gln");

                foreach (var item in n07_IMON_Temp)
                {
                    var row = dt.NewRow();

                    row["N07_KODAS_IS"] = item.N07_KODAS_IS;
                    row["N07_PAV"] = item.N07_PAV;
                    row["N07_RESURSAS"] = item.N07_RESURSAS;
                    row["N07_KODAS_RE"] = item.N07_KODAS_RE;
                    row["N07_PAD_TIP"] = item.N07_PAD_TIP;
                    row["N07_PAD_GR1"] = item.N07_PAD_GR1;
                    row["N07_PAD_GR2"] = item.N07_PAD_GR2;
                    row["N07_EIL1"] = item.N07_EIL1;
                    row["N07_EIL2"] = item.N07_EIL2;
                    row["N07_EIL3"] = item.N07_EIL3;
                    row["N07_NUTOLES"] = item.N07_NUTOLES;
                    row["N07_FIX_POZ"] = item.N07_FIX_POZ;
                    row["N07_PVM_KAIN"] = item.N07_PVM_KAIN;
                    row["N07_IM_ID"] = item.N07_IM_ID;
                    row["N07_NUOLAIDOS"] = item.N07_NUOLAIDOS;
                    row["N07_KAINA_POZ"] = item.N07_KAINA_POZ;
                    row["N07_KODAS_SS"] = item.N07_KODAS_SS;
                    row["N07_POZ_DATE"] = item.N07_POZ_DATE;
                    row["N07_BEG_DATE"] = item.N07_BEG_DATE;
                    row["N07_END_DATE"] = item.N07_END_DATE;
                    row["N07_ADDUSR"] = item.N07_ADDUSR;
                    row["N07_USERIS"] = item.N07_USERIS;
                    row["N07_R_DATE"] = item.N07_R_DATE;
                    row["N07_KODAS_VS"] = item.N07_KODAS_VS;
                    row["N07_KODAS_LS_1"] = item.N07_KODAS_LS_1;
                    row["N07_KODAS_LS_2"] = item.N07_KODAS_LS_2;
                    row["N07_KODAS_LS_3"] = item.N07_KODAS_LS_3;
                    row["N07_KODAS_LS_4"] = item.N07_KODAS_LS_4;
                    row["N07_KODAS_TM"] = item.N07_KODAS_TM;
                    row["N07_REZERVAS"] = item.N07_REZERVAS;
                    row["N07_KODAS_LS_5"] = item.N07_KODAS_LS_5;
                    row["N07_KODAS_LS_6"] = item.N07_KODAS_LS_6;
                    row["N07_KODAS_LS_7"] = item.N07_KODAS_LS_7;
                    row["N07_KODAS_LS_8"] = item.N07_KODAS_LS_8;
                    row["N07_VADOVAS"] = item.N07_VADOVAS;
                    row["N07_TELEF"] = item.N07_TELEF;
                    row["N07_FAX"] = item.N07_FAX;
                    row["N07_EIL4"] = item.N07_EIL4;
                    row["N07_EIL5"] = item.N07_EIL5;
                    row["N07_EIL6"] = item.N07_EIL6;
                    row["N07_KODAS_FR_LNF"] = item.N07_KODAS_FR_LNF;
                    row["N07_KODAS_TM_P"] = item.N07_KODAS_TM_P;
                    row["N07_KODAS_ZN"] = item.N07_KODAS_ZN;
                    row["n07_gln"] = item.n07_gln;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[N07_IMON]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static void KLP_T02_DKS_DataTransferFunction(List<T02_DKS> t02_DKS_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("T02_KODAS_SS");
                dt.Columns.Add("T02_METAI");
                dt.Columns.Add("T02_KODAS_IS");
                dt.Columns.Add("T02_KODAS_OS");
                dt.Columns.Add("T02_KODAS_OS_C");
                dt.Columns.Add("T02_SERIJA");
                dt.Columns.Add("T02_DEB_01");
                dt.Columns.Add("T02_CRE_01");
                dt.Columns.Add("T02_DEB_02");
                dt.Columns.Add("T02_CRE_02");
                dt.Columns.Add("T02_DEB_03");
                dt.Columns.Add("T02_CRE_03");
                dt.Columns.Add("T02_DEB_04");
                dt.Columns.Add("T02_CRE_04");
                dt.Columns.Add("T02_DEB_05");
                dt.Columns.Add("T02_CRE_05");
                dt.Columns.Add("T02_DEB_06");
                dt.Columns.Add("T02_CRE_06");
                dt.Columns.Add("T02_DEB_07");
                dt.Columns.Add("T02_CRE_07");
                dt.Columns.Add("T02_DEB_08");
                dt.Columns.Add("T02_CRE_08");
                dt.Columns.Add("T02_DEB_09");
                dt.Columns.Add("T02_CRE_09");
                dt.Columns.Add("T02_DEB_10");
                dt.Columns.Add("T02_CRE_10");
                dt.Columns.Add("T02_DEB_11");
                dt.Columns.Add("T02_CRE_11");
                dt.Columns.Add("T02_DEB_12");
                dt.Columns.Add("T02_CRE_12");
                dt.Columns.Add("T02_USERIS");
                dt.Columns.Add("T02_R_DATE");
                dt.Columns.Add("T02_ID");
                dt.Columns.Add("T02_EIL_NR");
                dt.Columns.Add("T02_KODAS_SM");
                dt.Columns.Add("T02_DIM01");
                dt.Columns.Add("T02_DIM02");
                dt.Columns.Add("T02_DIM03");
                dt.Columns.Add("T02_DIM04");
                dt.Columns.Add("T02_DIM05");
                dt.Columns.Add("T02_DIM06");
                dt.Columns.Add("T02_DIM07");
                dt.Columns.Add("T02_DIM08");
                dt.Columns.Add("T02_DIM09");
                dt.Columns.Add("T02_DIM10");
                dt.Columns.Add("T02_DIM11");
                dt.Columns.Add("T02_DIM12");
                dt.Columns.Add("T02_DIM13");
                dt.Columns.Add("T02_DIM14");
                dt.Columns.Add("T02_DIM15");

                foreach (var item in t02_DKS_Temp)
                {
                    var row = dt.NewRow();

                    row["T02_KODAS_SS"] = item.T02_KODAS_SS;
                    row["T02_METAI"] = item.T02_METAI;
                    row["T02_KODAS_IS"] = item.T02_KODAS_IS;
                    row["T02_KODAS_OS"] = item.T02_KODAS_OS;
                    row["T02_KODAS_OS_C"] = item.T02_KODAS_OS_C;
                    row["T02_SERIJA"] = item.T02_SERIJA;
                    row["T02_DEB_01"] = item.T02_DEB_01;
                    row["T02_CRE_01"] = item.T02_CRE_01;
                    row["T02_DEB_02"] = item.T02_DEB_02;
                    row["T02_CRE_02"] = item.T02_CRE_02;
                    row["T02_DEB_03"] = item.T02_DEB_03;
                    row["T02_CRE_03"] = item.T02_CRE_03;
                    row["T02_DEB_04"] = item.T02_DEB_04;
                    row["T02_CRE_04"] = item.T02_CRE_04;
                    row["T02_DEB_05"] = item.T02_DEB_05;
                    row["T02_CRE_05"] = item.T02_CRE_05;
                    row["T02_DEB_06"] = item.T02_DEB_06;
                    row["T02_CRE_06"] = item.T02_CRE_06;
                    row["T02_DEB_07"] = item.T02_DEB_07;
                    row["T02_CRE_07"] = item.T02_CRE_07;
                    row["T02_DEB_08"] = item.T02_DEB_08;
                    row["T02_CRE_08"] = item.T02_CRE_08;
                    row["T02_DEB_09"] = item.T02_DEB_09;
                    row["T02_CRE_09"] = item.T02_CRE_09;
                    row["T02_DEB_10"] = item.T02_DEB_10;
                    row["T02_CRE_10"] = item.T02_CRE_10;
                    row["T02_DEB_11"] = item.T02_DEB_11;
                    row["T02_CRE_11"] = item.T02_CRE_11;
                    row["T02_DEB_12"] = item.T02_DEB_12;
                    row["T02_CRE_12"] = item.T02_CRE_12;
                    row["T02_USERIS"] = item.T02_USERIS;
                    row["T02_R_DATE"] = item.T02_R_DATE;
                    row["T02_ID"] = item.T02_ID;
                    row["T02_EIL_NR"] = item.T02_EIL_NR;
                    row["T02_KODAS_SM"] = item.T02_KODAS_SM;
                    row["T02_DIM01"] = item.T02_DIM01;
                    row["T02_DIM02"] = item.T02_DIM02;
                    row["T02_DIM03"] = item.T02_DIM03;
                    row["T02_DIM04"] = item.T02_DIM04;
                    row["T02_DIM05"] = item.T02_DIM05;
                    row["T02_DIM06"] = item.T02_DIM06;
                    row["T02_DIM07"] = item.T02_DIM07;
                    row["T02_DIM08"] = item.T02_DIM08;
                    row["T02_DIM09"] = item.T02_DIM09;
                    row["T02_DIM10"] = item.T02_DIM10;
                    row["T02_DIM11"] = item.T02_DIM11;
                    row["T02_DIM12"] = item.T02_DIM12;
                    row["T02_DIM13"] = item.T02_DIM13;
                    row["T02_DIM14"] = item.T02_DIM14;
                    row["T02_DIM15"] = item.T02_DIM15;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[T02_DKS]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_T02_DKS_DataTransferFunction(List<T02_DKS> t02_DKS_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("T02_KODAS_SS");
                dt.Columns.Add("T02_METAI");
                dt.Columns.Add("T02_KODAS_IS");
                dt.Columns.Add("T02_KODAS_OS");
                dt.Columns.Add("T02_KODAS_OS_C");
                dt.Columns.Add("T02_SERIJA");
                dt.Columns.Add("T02_DEB_01");
                dt.Columns.Add("T02_CRE_01");
                dt.Columns.Add("T02_DEB_02");
                dt.Columns.Add("T02_CRE_02");
                dt.Columns.Add("T02_DEB_03");
                dt.Columns.Add("T02_CRE_03");
                dt.Columns.Add("T02_DEB_04");
                dt.Columns.Add("T02_CRE_04");
                dt.Columns.Add("T02_DEB_05");
                dt.Columns.Add("T02_CRE_05");
                dt.Columns.Add("T02_DEB_06");
                dt.Columns.Add("T02_CRE_06");
                dt.Columns.Add("T02_DEB_07");
                dt.Columns.Add("T02_CRE_07");
                dt.Columns.Add("T02_DEB_08");
                dt.Columns.Add("T02_CRE_08");
                dt.Columns.Add("T02_DEB_09");
                dt.Columns.Add("T02_CRE_09");
                dt.Columns.Add("T02_DEB_10");
                dt.Columns.Add("T02_CRE_10");
                dt.Columns.Add("T02_DEB_11");
                dt.Columns.Add("T02_CRE_11");
                dt.Columns.Add("T02_DEB_12");
                dt.Columns.Add("T02_CRE_12");
                dt.Columns.Add("T02_USERIS");
                dt.Columns.Add("T02_R_DATE");
                dt.Columns.Add("T02_ID");
                dt.Columns.Add("T02_EIL_NR");
                dt.Columns.Add("T02_KODAS_SM");
                dt.Columns.Add("T02_DIM01");
                dt.Columns.Add("T02_DIM02");
                dt.Columns.Add("T02_DIM03");
                dt.Columns.Add("T02_DIM04");
                dt.Columns.Add("T02_DIM05");
                dt.Columns.Add("T02_DIM06");
                dt.Columns.Add("T02_DIM07");
                dt.Columns.Add("T02_DIM08");
                dt.Columns.Add("T02_DIM09");
                dt.Columns.Add("T02_DIM10");
                dt.Columns.Add("T02_DIM11");
                dt.Columns.Add("T02_DIM12");
                dt.Columns.Add("T02_DIM13");
                dt.Columns.Add("T02_DIM14");
                dt.Columns.Add("T02_DIM15");

                foreach (var item in t02_DKS_Temp)
                {
                    var row = dt.NewRow();

                    row["T02_KODAS_SS"] = item.T02_KODAS_SS;
                    row["T02_METAI"] = item.T02_METAI;
                    row["T02_KODAS_IS"] = item.T02_KODAS_IS;
                    row["T02_KODAS_OS"] = item.T02_KODAS_OS;
                    row["T02_KODAS_OS_C"] = item.T02_KODAS_OS_C;
                    row["T02_SERIJA"] = item.T02_SERIJA;
                    row["T02_DEB_01"] = item.T02_DEB_01;
                    row["T02_CRE_01"] = item.T02_CRE_01;
                    row["T02_DEB_02"] = item.T02_DEB_02;
                    row["T02_CRE_02"] = item.T02_CRE_02;
                    row["T02_DEB_03"] = item.T02_DEB_03;
                    row["T02_CRE_03"] = item.T02_CRE_03;
                    row["T02_DEB_04"] = item.T02_DEB_04;
                    row["T02_CRE_04"] = item.T02_CRE_04;
                    row["T02_DEB_05"] = item.T02_DEB_05;
                    row["T02_CRE_05"] = item.T02_CRE_05;
                    row["T02_DEB_06"] = item.T02_DEB_06;
                    row["T02_CRE_06"] = item.T02_CRE_06;
                    row["T02_DEB_07"] = item.T02_DEB_07;
                    row["T02_CRE_07"] = item.T02_CRE_07;
                    row["T02_DEB_08"] = item.T02_DEB_08;
                    row["T02_CRE_08"] = item.T02_CRE_08;
                    row["T02_DEB_09"] = item.T02_DEB_09;
                    row["T02_CRE_09"] = item.T02_CRE_09;
                    row["T02_DEB_10"] = item.T02_DEB_10;
                    row["T02_CRE_10"] = item.T02_CRE_10;
                    row["T02_DEB_11"] = item.T02_DEB_11;
                    row["T02_CRE_11"] = item.T02_CRE_11;
                    row["T02_DEB_12"] = item.T02_DEB_12;
                    row["T02_CRE_12"] = item.T02_CRE_12;
                    row["T02_USERIS"] = item.T02_USERIS;
                    row["T02_R_DATE"] = item.T02_R_DATE;
                    row["T02_ID"] = item.T02_ID;
                    row["T02_EIL_NR"] = item.T02_EIL_NR;
                    row["T02_KODAS_SM"] = item.T02_KODAS_SM;
                    row["T02_DIM01"] = item.T02_DIM01;
                    row["T02_DIM02"] = item.T02_DIM02;
                    row["T02_DIM03"] = item.T02_DIM03;
                    row["T02_DIM04"] = item.T02_DIM04;
                    row["T02_DIM05"] = item.T02_DIM05;
                    row["T02_DIM06"] = item.T02_DIM06;
                    row["T02_DIM07"] = item.T02_DIM07;
                    row["T02_DIM08"] = item.T02_DIM08;
                    row["T02_DIM09"] = item.T02_DIM09;
                    row["T02_DIM10"] = item.T02_DIM10;
                    row["T02_DIM11"] = item.T02_DIM11;
                    row["T02_DIM12"] = item.T02_DIM12;
                    row["T02_DIM13"] = item.T02_DIM13;
                    row["T02_DIM14"] = item.T02_DIM14;
                    row["T02_DIM15"] = item.T02_DIM15;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[T02_DKS]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static void KLP_I06_PARH_DataTransferFunction(List<I06_PARH> i06_PARH_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I06_KODAS_PO");
                dt.Columns.Add("I06_OP_TIP");
                dt.Columns.Add("I06_VAL_POZ");
                dt.Columns.Add("I06_PVM_TIP");
                dt.Columns.Add("I06_OP_STORNO");
                dt.Columns.Add("I06_DOK_NR");
                dt.Columns.Add("I06_OP_DATA");
                dt.Columns.Add("I06_DOK_DATA");
                dt.Columns.Add("I06_KODAS_MS");
                dt.Columns.Add("I06_KODAS_KS");
                dt.Columns.Add("I06_KODAS_SS");
                dt.Columns.Add("I06_PAV");
                dt.Columns.Add("I06_ADR");
                dt.Columns.Add("I06_ATSTOVAS");
                dt.Columns.Add("I06_KODAS_VS");
                dt.Columns.Add("I06_PAV2");
                dt.Columns.Add("I06_ADR2");
                dt.Columns.Add("I06_ADR3");
                dt.Columns.Add("I06_KODAS_VL");
                dt.Columns.Add("I06_KODAS_XS");
                dt.Columns.Add("I06_KODAS_SS_P");
                dt.Columns.Add("I06_PASTABOS");
                dt.Columns.Add("I06_MOK_DOK");
                dt.Columns.Add("I06_MOK_SUMA");
                dt.Columns.Add("I06_KODAS_SS_M");
                dt.Columns.Add("I06_SUMA_VAL");
                dt.Columns.Add("I06_SUMA");
                dt.Columns.Add("I06_SUMA_PVM");
                dt.Columns.Add("I06_KURSAS");
                dt.Columns.Add("I06_PERKELTA");
                dt.Columns.Add("I06_ADDUSR");
                dt.Columns.Add("I06_R_DATE");
                dt.Columns.Add("I06_USERIS");
                dt.Columns.Add("I06_KODAS_AU");
                dt.Columns.Add("I06_KODAS_SM");
                dt.Columns.Add("I06_INTRASTAT");
                dt.Columns.Add("I06_DOK_REG");
                dt.Columns.Add("I06_KODAS_AK");
                dt.Columns.Add("I06_SUMA_WK");
                dt.Columns.Add("I06_KODAS_LS_1");
                dt.Columns.Add("I06_KODAS_LS_2");
                dt.Columns.Add("I06_KODAS_LS_3");
                dt.Columns.Add("I06_KODAS_LS_4");
                dt.Columns.Add("I06_VAL_POZ_PVM");
                dt.Columns.Add("I06_PVM_VAL");
                dt.Columns.Add("I06_WEB_POZ");
                dt.Columns.Add("I06_WEB_ATAS");
                dt.Columns.Add("I06_WEB_PERKELTA");
                dt.Columns.Add("I06_WEB_PERKELTA_I");
                dt.Columns.Add("I06_KODAS_ZN");
                dt.Columns.Add("I06_BUSENA");
                dt.Columns.Add("I06_APRASYMAS1");
                dt.Columns.Add("I06_APRASYMAS2");
                dt.Columns.Add("I06_APRASYMAS3");
                dt.Columns.Add("I06_ISAF");
                dt.Columns.Add("i06_pvm_skol");

                foreach (var item in i06_PARH_Temp)
                {
                    var row = dt.NewRow();

                    row["I06_KODAS_PO"] = item.I06_KODAS_PO;
                    row["I06_OP_TIP"] = item.I06_OP_TIP;
                    row["I06_VAL_POZ"] = item.I06_VAL_POZ;
                    row["I06_PVM_TIP"] = item.I06_PVM_TIP;
                    row["I06_OP_STORNO"] = item.I06_OP_STORNO;
                    row["I06_DOK_NR"] = item.I06_DOK_NR;
                    row["I06_OP_DATA"] = item.I06_OP_DATA;
                    row["I06_DOK_DATA"] = item.I06_DOK_DATA;
                    row["I06_KODAS_MS"] = item.I06_KODAS_MS;
                    row["I06_KODAS_KS"] = item.I06_KODAS_KS;
                    row["I06_KODAS_SS"] = item.I06_KODAS_SS;
                    row["I06_PAV"] = item.I06_PAV;
                    row["I06_ADR"] = item.I06_ADR;
                    row["I06_ATSTOVAS"] = item.I06_ATSTOVAS;
                    row["I06_KODAS_VS"] = item.I06_KODAS_VS;
                    row["I06_PAV2"] = item.I06_PAV2;
                    row["I06_ADR2"] = item.I06_ADR2;
                    row["I06_ADR3"] = item.I06_ADR3;
                    row["I06_KODAS_VL"] = item.I06_KODAS_VL;
                    row["I06_KODAS_XS"] = item.I06_KODAS_XS;
                    row["I06_KODAS_SS_P"] = item.I06_KODAS_SS_P;
                    row["I06_PASTABOS"] = item.I06_PASTABOS;
                    row["I06_MOK_DOK"] = item.I06_MOK_DOK;
                    row["I06_MOK_SUMA"] = item.I06_MOK_SUMA;
                    row["I06_KODAS_SS_M"] = item.I06_KODAS_SS_M;
                    row["I06_SUMA_VAL"] = item.I06_SUMA_VAL;
                    row["I06_SUMA"] = item.I06_SUMA;
                    row["I06_SUMA_PVM"] = item.I06_SUMA_PVM;
                    row["I06_KURSAS"] = item.I06_KURSAS;
                    row["I06_PERKELTA"] = item.I06_PERKELTA;
                    row["I06_ADDUSR"] = item.I06_ADDUSR;
                    row["I06_R_DATE"] = item.I06_R_DATE;
                    row["I06_USERIS"] = item.I06_USERIS;
                    row["I06_KODAS_AU"] = item.I06_KODAS_AU;
                    row["I06_KODAS_SM"] = item.I06_KODAS_SM;
                    row["I06_INTRASTAT"] = item.I06_INTRASTAT;
                    row["I06_DOK_REG"] = item.I06_DOK_REG;
                    row["I06_KODAS_AK"] = item.I06_KODAS_AK;
                    row["I06_SUMA_WK"] = item.I06_SUMA_WK;
                    row["I06_KODAS_LS_1"] = item.I06_KODAS_LS_1;
                    row["I06_KODAS_LS_2"] = item.I06_KODAS_LS_2;
                    row["I06_KODAS_LS_3"] = item.I06_KODAS_LS_3;
                    row["I06_KODAS_LS_4"] = item.I06_KODAS_LS_4;
                    row["I06_VAL_POZ_PVM"] = item.I06_VAL_POZ_PVM;
                    row["I06_PVM_VAL"] = item.I06_PVM_VAL;
                    row["I06_WEB_POZ"] = item.I06_WEB_POZ;
                    row["I06_WEB_ATAS"] = item.I06_WEB_ATAS;
                    row["I06_WEB_PERKELTA"] = item.I06_WEB_PERKELTA;
                    row["I06_WEB_PERKELTA_I"] = item.I06_WEB_PERKELTA_I;
                    row["I06_KODAS_ZN"] = item.I06_KODAS_ZN;
                    row["I06_BUSENA"] = item.I06_BUSENA;
                    row["I06_APRASYMAS1"] = item.I06_APRASYMAS1;
                    row["I06_APRASYMAS2"] = item.I06_APRASYMAS2;
                    row["I06_APRASYMAS3"] = item.I06_APRASYMAS3;
                    row["I06_ISAF"] = item.I06_ISAF;
                    row["i06_pvm_skol"] = item.i06_pvm_skol;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[I06_PARH]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_I06_PARH_DataTransferFunction(List<I06_PARH> i06_PARH_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I06_KODAS_PO");
                dt.Columns.Add("I06_OP_TIP");
                dt.Columns.Add("I06_VAL_POZ");
                dt.Columns.Add("I06_PVM_TIP");
                dt.Columns.Add("I06_OP_STORNO");
                dt.Columns.Add("I06_DOK_NR");
                dt.Columns.Add("I06_OP_DATA");
                dt.Columns.Add("I06_DOK_DATA");
                dt.Columns.Add("I06_KODAS_MS");
                dt.Columns.Add("I06_KODAS_KS");
                dt.Columns.Add("I06_KODAS_SS");
                dt.Columns.Add("I06_PAV");
                dt.Columns.Add("I06_ADR");
                dt.Columns.Add("I06_ATSTOVAS");
                dt.Columns.Add("I06_KODAS_VS");
                dt.Columns.Add("I06_PAV2");
                dt.Columns.Add("I06_ADR2");
                dt.Columns.Add("I06_ADR3");
                dt.Columns.Add("I06_KODAS_VL");
                dt.Columns.Add("I06_KODAS_XS");
                dt.Columns.Add("I06_KODAS_SS_P");
                dt.Columns.Add("I06_PASTABOS");
                dt.Columns.Add("I06_MOK_DOK");
                dt.Columns.Add("I06_MOK_SUMA");
                dt.Columns.Add("I06_KODAS_SS_M");
                dt.Columns.Add("I06_SUMA_VAL");
                dt.Columns.Add("I06_SUMA");
                dt.Columns.Add("I06_SUMA_PVM");
                dt.Columns.Add("I06_KURSAS");
                dt.Columns.Add("I06_PERKELTA");
                dt.Columns.Add("I06_ADDUSR");
                dt.Columns.Add("I06_R_DATE");
                dt.Columns.Add("I06_USERIS");
                dt.Columns.Add("I06_KODAS_AU");
                dt.Columns.Add("I06_KODAS_SM");
                dt.Columns.Add("I06_INTRASTAT");
                dt.Columns.Add("I06_DOK_REG");
                dt.Columns.Add("I06_KODAS_AK");
                dt.Columns.Add("I06_SUMA_WK");
                dt.Columns.Add("I06_KODAS_LS_1");
                dt.Columns.Add("I06_KODAS_LS_2");
                dt.Columns.Add("I06_KODAS_LS_3");
                dt.Columns.Add("I06_KODAS_LS_4");
                dt.Columns.Add("I06_VAL_POZ_PVM");
                dt.Columns.Add("I06_PVM_VAL");
                dt.Columns.Add("I06_WEB_POZ");
                dt.Columns.Add("I06_WEB_ATAS");
                dt.Columns.Add("I06_WEB_PERKELTA");
                dt.Columns.Add("I06_WEB_PERKELTA_I");
                dt.Columns.Add("I06_KODAS_ZN");
                dt.Columns.Add("I06_BUSENA");
                dt.Columns.Add("I06_APRASYMAS1");
                dt.Columns.Add("I06_APRASYMAS2");
                dt.Columns.Add("I06_APRASYMAS3");
                dt.Columns.Add("I06_ISAF");
                dt.Columns.Add("i06_pvm_skol");

                foreach (var item in i06_PARH_Temp)
                {
                    var row = dt.NewRow();

                    row["I06_KODAS_PO"] = item.I06_KODAS_PO;
                    row["I06_OP_TIP"] = item.I06_OP_TIP;
                    row["I06_VAL_POZ"] = item.I06_VAL_POZ;
                    row["I06_PVM_TIP"] = item.I06_PVM_TIP;
                    row["I06_OP_STORNO"] = item.I06_OP_STORNO;
                    row["I06_DOK_NR"] = item.I06_DOK_NR;
                    row["I06_OP_DATA"] = item.I06_OP_DATA;
                    row["I06_DOK_DATA"] = item.I06_DOK_DATA;
                    row["I06_KODAS_MS"] = item.I06_KODAS_MS;
                    row["I06_KODAS_KS"] = item.I06_KODAS_KS;
                    row["I06_KODAS_SS"] = item.I06_KODAS_SS;
                    row["I06_PAV"] = item.I06_PAV;
                    row["I06_ADR"] = item.I06_ADR;
                    row["I06_ATSTOVAS"] = item.I06_ATSTOVAS;
                    row["I06_KODAS_VS"] = item.I06_KODAS_VS;
                    row["I06_PAV2"] = item.I06_PAV2;
                    row["I06_ADR2"] = item.I06_ADR2;
                    row["I06_ADR3"] = item.I06_ADR3;
                    row["I06_KODAS_VL"] = item.I06_KODAS_VL;
                    row["I06_KODAS_XS"] = item.I06_KODAS_XS;
                    row["I06_KODAS_SS_P"] = item.I06_KODAS_SS_P;
                    row["I06_PASTABOS"] = item.I06_PASTABOS;
                    row["I06_MOK_DOK"] = item.I06_MOK_DOK;
                    row["I06_MOK_SUMA"] = item.I06_MOK_SUMA;
                    row["I06_KODAS_SS_M"] = item.I06_KODAS_SS_M;
                    row["I06_SUMA_VAL"] = item.I06_SUMA_VAL;
                    row["I06_SUMA"] = item.I06_SUMA;
                    row["I06_SUMA_PVM"] = item.I06_SUMA_PVM;
                    row["I06_KURSAS"] = item.I06_KURSAS;
                    row["I06_PERKELTA"] = item.I06_PERKELTA;
                    row["I06_ADDUSR"] = item.I06_ADDUSR;
                    row["I06_R_DATE"] = item.I06_R_DATE;
                    row["I06_USERIS"] = item.I06_USERIS;
                    row["I06_KODAS_AU"] = item.I06_KODAS_AU;
                    row["I06_KODAS_SM"] = item.I06_KODAS_SM;
                    row["I06_INTRASTAT"] = item.I06_INTRASTAT;
                    row["I06_DOK_REG"] = item.I06_DOK_REG;
                    row["I06_KODAS_AK"] = item.I06_KODAS_AK;
                    row["I06_SUMA_WK"] = item.I06_SUMA_WK;
                    row["I06_KODAS_LS_1"] = item.I06_KODAS_LS_1;
                    row["I06_KODAS_LS_2"] = item.I06_KODAS_LS_2;
                    row["I06_KODAS_LS_3"] = item.I06_KODAS_LS_3;
                    row["I06_KODAS_LS_4"] = item.I06_KODAS_LS_4;
                    row["I06_VAL_POZ_PVM"] = item.I06_VAL_POZ_PVM;
                    row["I06_PVM_VAL"] = item.I06_PVM_VAL;
                    row["I06_WEB_POZ"] = item.I06_WEB_POZ;
                    row["I06_WEB_ATAS"] = item.I06_WEB_ATAS;
                    row["I06_WEB_PERKELTA"] = item.I06_WEB_PERKELTA;
                    row["I06_WEB_PERKELTA_I"] = item.I06_WEB_PERKELTA_I;
                    row["I06_KODAS_ZN"] = item.I06_KODAS_ZN;
                    row["I06_BUSENA"] = item.I06_BUSENA;
                    row["I06_APRASYMAS1"] = item.I06_APRASYMAS1;
                    row["I06_APRASYMAS2"] = item.I06_APRASYMAS2;
                    row["I06_APRASYMAS3"] = item.I06_APRASYMAS3;
                    row["I06_ISAF"] = item.I06_ISAF;
                    row["i06_pvm_skol"] = item.i06_pvm_skol;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[I06_PARH]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static void KLP_I17_VPRO_DataTransferFunction(List<I17_VPRO> i17_VPRO_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I17_KODAS_IS");
                dt.Columns.Add("I17_KODAS_PS");
                dt.Columns.Add("I17_KODAS_OS");
                dt.Columns.Add("I17_SERIJA");
                dt.Columns.Add("I17_KODAS_US_A");
                dt.Columns.Add("I17_KODAS_US");
                dt.Columns.Add("I17_FRAKCIJA");
                dt.Columns.Add("I17_KIEKIS");
                dt.Columns.Add("I17_ATIDUOTA");
                dt.Columns.Add("I17_REZERVAS");
                dt.Columns.Add("I17_PARD_UZS");
                dt.Columns.Add("I17_PIRK_UZS");
                dt.Columns.Add("I17_SUMA");
                dt.Columns.Add("I17_P_PIR_K");
                dt.Columns.Add("I17_P_PIR_D");
                dt.Columns.Add("I17_P_PAR_K");
                dt.Columns.Add("I17_P_PAR_D");
                dt.Columns.Add("I17_VID_UZS");
                dt.Columns.Add("I17_REIKALAVIMAS");
                dt.Columns.Add("I17_KELYJE");
                dt.Columns.Add("I17_KAINA");
                dt.Columns.Add("I17_USERIS");
                dt.Columns.Add("I17_ADDUSR");
                dt.Columns.Add("I17_R_DATE");

                foreach (var item in i17_VPRO_Temp)
                {
                    var row = dt.NewRow();

                    row["I17_KODAS_IS"] = item.I17_KODAS_IS;
                    row["I17_KODAS_PS"] = item.I17_KODAS_PS;
                    row["I17_KODAS_OS"] = item.I17_KODAS_OS;
                    row["I17_SERIJA"] = item.I17_SERIJA;
                    row["I17_KODAS_US_A"] = item.I17_KODAS_US_A;
                    row["I17_KODAS_US"] = item.I17_KODAS_US;
                    row["I17_FRAKCIJA"] = item.I17_FRAKCIJA;
                    row["I17_KIEKIS"] = item.I17_KIEKIS;
                    row["I17_ATIDUOTA"] = item.I17_ATIDUOTA;
                    row["I17_REZERVAS"] = item.I17_REZERVAS;
                    row["I17_PARD_UZS"] = item.I17_PARD_UZS;
                    row["I17_PIRK_UZS"] = item.I17_PIRK_UZS;
                    row["I17_SUMA"] = item.I17_SUMA;
                    row["I17_P_PIR_K"] = item.I17_P_PIR_K;
                    row["I17_P_PIR_D"] = item.I17_P_PIR_D;
                    row["I17_P_PAR_K"] = item.I17_P_PAR_K;
                    row["I17_P_PAR_D"] = item.I17_P_PAR_D;
                    row["I17_VID_UZS"] = item.I17_VID_UZS;
                    row["I17_REIKALAVIMAS"] = item.I17_REIKALAVIMAS;
                    row["I17_KELYJE"] = item.I17_KELYJE;
                    row["I17_KAINA"] = item.I17_KAINA;
                    row["I17_USERIS"] = item.I17_USERIS;
                    row["I17_ADDUSR"] = item.I17_ADDUSR;
                    row["I17_R_DATE"] = item.I17_R_DATE;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[I17_VPRO]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_I17_VPRO_DataTransferFunction(List<I17_VPRO> i17_VPRO_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I17_KODAS_IS");
                dt.Columns.Add("I17_KODAS_PS");
                dt.Columns.Add("I17_KODAS_OS");
                dt.Columns.Add("I17_SERIJA");
                dt.Columns.Add("I17_KODAS_US_A");
                dt.Columns.Add("I17_KODAS_US");
                dt.Columns.Add("I17_FRAKCIJA");
                dt.Columns.Add("I17_KIEKIS");
                dt.Columns.Add("I17_ATIDUOTA");
                dt.Columns.Add("I17_REZERVAS");
                dt.Columns.Add("I17_PARD_UZS");
                dt.Columns.Add("I17_PIRK_UZS");
                dt.Columns.Add("I17_SUMA");
                dt.Columns.Add("I17_P_PIR_K");
                dt.Columns.Add("I17_P_PIR_D");
                dt.Columns.Add("I17_P_PAR_K");
                dt.Columns.Add("I17_P_PAR_D");
                dt.Columns.Add("I17_VID_UZS");
                dt.Columns.Add("I17_REIKALAVIMAS");
                dt.Columns.Add("I17_KELYJE");
                dt.Columns.Add("I17_KAINA");
                dt.Columns.Add("I17_USERIS");
                dt.Columns.Add("I17_ADDUSR");
                dt.Columns.Add("I17_R_DATE");

                foreach (var item in i17_VPRO_Temp)
                {
                    var row = dt.NewRow();

                    row["I17_KODAS_IS"] = item.I17_KODAS_IS;
                    row["I17_KODAS_PS"] = item.I17_KODAS_PS;
                    row["I17_KODAS_OS"] = item.I17_KODAS_OS;
                    row["I17_SERIJA"] = item.I17_SERIJA;
                    row["I17_KODAS_US_A"] = item.I17_KODAS_US_A;
                    row["I17_KODAS_US"] = item.I17_KODAS_US;
                    row["I17_FRAKCIJA"] = item.I17_FRAKCIJA;
                    row["I17_KIEKIS"] = item.I17_KIEKIS;
                    row["I17_ATIDUOTA"] = item.I17_ATIDUOTA;
                    row["I17_REZERVAS"] = item.I17_REZERVAS;
                    row["I17_PARD_UZS"] = item.I17_PARD_UZS;
                    row["I17_PIRK_UZS"] = item.I17_PIRK_UZS;
                    row["I17_SUMA"] = item.I17_SUMA;
                    row["I17_P_PIR_K"] = item.I17_P_PIR_K;
                    row["I17_P_PIR_D"] = item.I17_P_PIR_D;
                    row["I17_P_PAR_K"] = item.I17_P_PAR_K;
                    row["I17_P_PAR_D"] = item.I17_P_PAR_D;
                    row["I17_VID_UZS"] = item.I17_VID_UZS;
                    row["I17_REIKALAVIMAS"] = item.I17_REIKALAVIMAS;
                    row["I17_KELYJE"] = item.I17_KELYJE;
                    row["I17_KAINA"] = item.I17_KAINA;
                    row["I17_USERIS"] = item.I17_USERIS;
                    row["I17_ADDUSR"] = item.I17_ADDUSR;
                    row["I17_R_DATE"] = item.I17_R_DATE;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[I17_VPRO]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static void KLP_T03_SDOK_DataTransferFunction(List<T03_SDOK> t03_SDOK_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("T03_KODAS_KS");
                dt.Columns.Add("T03_DOK_NR");
                dt.Columns.Add("T03_DATA_MOK");
                dt.Columns.Add("T03_KODAS_VL");
                dt.Columns.Add("T03_DATA_DOK");
                dt.Columns.Add("T03_DATA_DSK");
                dt.Columns.Add("T03_SUMA_DB_VL");
                dt.Columns.Add("T03_SUMA_CR_VL");
                dt.Columns.Add("T03_SUMA_DB");
                dt.Columns.Add("T03_SUMA_CR");
                dt.Columns.Add("T03_DSK_PROC");
                dt.Columns.Add("T03_SUMA_PLK");
                dt.Columns.Add("T03_USERIS");
                dt.Columns.Add("T03_R_DATE");

                foreach (var item in t03_SDOK_Temp)
                {
                    var row = dt.NewRow();

                    row["T03_KODAS_KS"] = item.T03_KODAS_KS;
                    row["T03_DOK_NR"] = item.T03_DOK_NR;
                    row["T03_DATA_MOK"] = (item.T03_DATA_MOK == DateTime.MinValue) ? (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue : item.T03_DATA_MOK;
                    row["T03_KODAS_VL"] = item.T03_KODAS_VL;
                    row["T03_DATA_DOK"] = (item.T03_DATA_DOK == DateTime.MinValue) ? (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue : item.T03_DATA_DOK;
                    row["T03_DATA_DSK"] = (item.T03_DATA_DSK == DateTime.MinValue) ? (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue : item.T03_DATA_DSK;
                    row["T03_SUMA_DB_VL"] = item.T03_SUMA_DB_VL;
                    row["T03_SUMA_CR_VL"] = item.T03_SUMA_CR_VL;
                    row["T03_SUMA_DB"] = item.T03_SUMA_DB;
                    row["T03_SUMA_CR"] = item.T03_SUMA_CR;
                    row["T03_DSK_PROC"] = item.T03_DSK_PROC;
                    row["T03_SUMA_PLK"] = item.T03_SUMA_PLK;
                    row["T03_USERIS"] = (item.T03_USERIS == null) ? "" : item.T03_USERIS;
                    row["T03_R_DATE"] = (item.T03_R_DATE == DateTime.MinValue) ? (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue : item.T03_R_DATE;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[T03_SDOK]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_T03_SDOK_DataTransferFunction(List<T03_SDOK> t03_SDOK_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("T03_KODAS_KS");
                dt.Columns.Add("T03_DOK_NR");
                dt.Columns.Add("T03_DATA_MOK");
                dt.Columns.Add("T03_KODAS_VL");
                dt.Columns.Add("T03_DATA_DOK");
                dt.Columns.Add("T03_DATA_DSK");
                dt.Columns.Add("T03_SUMA_DB_VL");
                dt.Columns.Add("T03_SUMA_CR_VL");
                dt.Columns.Add("T03_SUMA_DB");
                dt.Columns.Add("T03_SUMA_CR");
                dt.Columns.Add("T03_DSK_PROC");
                dt.Columns.Add("T03_SUMA_PLK");
                dt.Columns.Add("T03_USERIS");
                dt.Columns.Add("T03_R_DATE");

                foreach (var item in t03_SDOK_Temp)
                {
                    var row = dt.NewRow();

                    row["T03_KODAS_KS"] = item.T03_KODAS_KS;
                    row["T03_DOK_NR"] = item.T03_DOK_NR;
                    row["T03_DATA_MOK"] = (item.T03_DATA_MOK == DateTime.MinValue) ? (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue : item.T03_DATA_MOK;
                    row["T03_KODAS_VL"] = item.T03_KODAS_VL;
                    row["T03_DATA_DOK"] = (item.T03_DATA_DOK == DateTime.MinValue) ? (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue : item.T03_DATA_DOK;
                    row["T03_DATA_DSK"] = (item.T03_DATA_DSK == DateTime.MinValue) ? (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue : item.T03_DATA_DSK;
                    row["T03_SUMA_DB_VL"] = item.T03_SUMA_DB_VL;
                    row["T03_SUMA_CR_VL"] = item.T03_SUMA_CR_VL;
                    row["T03_SUMA_DB"] = item.T03_SUMA_DB;
                    row["T03_SUMA_CR"] = item.T03_SUMA_CR;
                    row["T03_DSK_PROC"] = item.T03_DSK_PROC;
                    row["T03_SUMA_PLK"] = item.T03_SUMA_PLK;
                    row["T03_USERIS"] = (item.T03_USERIS == null) ? "" : item.T03_USERIS;
                    row["T03_R_DATE"] = (item.T03_R_DATE == DateTime.MinValue) ? (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue : item.T03_R_DATE;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[T03_SDOK]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static void KLP_N17_PROD_DataTransferFunction(List<N17_PROD> n17_PROD_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("N17_KODAS_PS");
                dt.Columns.Add("N17_TIPAS");
                dt.Columns.Add("N17_KODAS_P1");
                dt.Columns.Add("N17_KODAS_P2");
                dt.Columns.Add("N17_KODAS_US");
                dt.Columns.Add("N17_PAV");
                dt.Columns.Add("N17_PAVU");
                dt.Columns.Add("N17_KODAS_KS");
                dt.Columns.Add("N17_KOD_T");
                dt.Columns.Add("N17_KODAS_KS1");
                dt.Columns.Add("N17_KOD_T1");
                dt.Columns.Add("N17_KODAS_KS2");
                dt.Columns.Add("N17_KOD_T2");
                dt.Columns.Add("N17_KODAS_VS");
                dt.Columns.Add("N17_KODAS_ES");
                dt.Columns.Add("N17_UZSIGUL");
                dt.Columns.Add("N17_BAZ_KIEKIS");
                dt.Columns.Add("N17_ASSEMBLY");
                dt.Columns.Add("N17_KODAS_LS_1");
                dt.Columns.Add("N17_KODAS_LS_2");
                dt.Columns.Add("N17_KODAS_LS_3");
                dt.Columns.Add("N17_KODAS_LS_4");
                dt.Columns.Add("N17_KODAS_DS");
                dt.Columns.Add("N17_NUOL_GR");
                dt.Columns.Add("N17_GALIOJA");
                dt.Columns.Add("N17_MOKESTIS");
                dt.Columns.Add("N17_TAX");
                dt.Columns.Add("N17_KODAS_KS_G");
                dt.Columns.Add("N17_KODAS_GS");
                dt.Columns.Add("N17_INSTR_POZ");
                dt.Columns.Add("N17_INSTR_TIP");
                dt.Columns.Add("N17_INSTR_VYK");
                dt.Columns.Add("N17_INSTR_DATE");
                dt.Columns.Add("N17_INSTR_FILE");
                dt.Columns.Add("N17_URM_POZ");
                dt.Columns.Add("N17_URM_DATEIN");
                dt.Columns.Add("N17_URM_DATEOU");
                dt.Columns.Add("N17_KREPS_POZ");
                dt.Columns.Add("N17_KREPS_KTG");
                dt.Columns.Add("N17_KREPS_MIN");
                dt.Columns.Add("N17_GARANT_POZ");
                dt.Columns.Add("N17_GARANT_MEN");
                dt.Columns.Add("N17_KODAS_KS3");
                dt.Columns.Add("N17_TEMPER_POZ");
                dt.Columns.Add("N17_TEMPER_MAX");
                dt.Columns.Add("N17_TEMPER_MIN");
                dt.Columns.Add("N17_TEMPER_TXT");
                dt.Columns.Add("N17_SERTIF_POZ");
                dt.Columns.Add("N17_KODAS_MS");
                dt.Columns.Add("N17_ANTKAINIS");
                dt.Columns.Add("N17_MAX_NUOL");
                dt.Columns.Add("N17_EX_IM_FRAC");
                dt.Columns.Add("N17_G_TIME");
                dt.Columns.Add("N17_KODAS_OS");
                dt.Columns.Add("N17_VAZ_LAIK");
                dt.Columns.Add("N17_UZS_LAIK");
                dt.Columns.Add("N17_PAP_LAIK");
                dt.Columns.Add("N17_SAN_COST");
                dt.Columns.Add("N17_UZS_COST");
                dt.Columns.Add("N17_TRA_COST");
                dt.Columns.Add("N17_MEN_PAV");
                dt.Columns.Add("N17_MUIT_KOD");
                dt.Columns.Add("N17_SK_KODAS");
                dt.Columns.Add("N17_INTERNET");
                dt.Columns.Add("N17_DUM_POZ");
                dt.Columns.Add("N17_DUM_TIP");
                dt.Columns.Add("N17_DUM_D_IN");
                dt.Columns.Add("N17_DUM_D_OUT");
                dt.Columns.Add("N17_MUITO_PROC");
                dt.Columns.Add("N17_AKCIZO_PROC");
                dt.Columns.Add("N17_PASTABOS");
                dt.Columns.Add("N17_POZ_DATE");
                dt.Columns.Add("N17_BEG_DATE");
                dt.Columns.Add("N17_END_DATE");
                dt.Columns.Add("N17_USERIS");
                dt.Columns.Add("N17_R_DATE");
                dt.Columns.Add("N17_ADD_DATE");
                dt.Columns.Add("N17_ADDUSR");
                dt.Columns.Add("N17_MIN_VISO");
                dt.Columns.Add("N17_SERT_POZ");
                dt.Columns.Add("N17_KAT_POZ");
                dt.Columns.Add("N17_BROK_POZ");
                dt.Columns.Add("N17_KODAS_PS_G");
                dt.Columns.Add("N17_DATA_BR");
                dt.Columns.Add("N17_KODAS_VS_T");
                dt.Columns.Add("N17_KODAS_MS_A");
                dt.Columns.Add("N17_KODAS_MS_M");
                dt.Columns.Add("N17_AR_NAUJA");
                dt.Columns.Add("N17_DATA_NAUJA");
                dt.Columns.Add("N17_MIN_ANTK");
                dt.Columns.Add("N17_KODAS_LS_5");
                dt.Columns.Add("N17_KODAS_LS_6");
                dt.Columns.Add("N17_KODAS_LS_7");
                dt.Columns.Add("N17_KODAS_LS_8");
                dt.Columns.Add("N17_MIN_ANTK_UR");
                dt.Columns.Add("N17_MIN_ANTK_UR_D");
                dt.Columns.Add("N17_MAX_ANTK");
                dt.Columns.Add("N17_SVS_GALIOJA");
                dt.Columns.Add("N17_SVS_GALIOJA_D");
                dt.Columns.Add("N17_SVS_PARTIJA");
                dt.Columns.Add("N17_PAV_K1");
                dt.Columns.Add("N17_PAV_K2");
                dt.Columns.Add("N17_PAV_K3");

                foreach (var item in n17_PROD_Temp)
                {
                    var row = dt.NewRow();

                    row["N17_KODAS_PS"] = item.N17_KODAS_PS;
                    row["N17_TIPAS"] = item.N17_TIPAS;
                    row["N17_KODAS_P1"] = item.N17_KODAS_P1;
                    row["N17_KODAS_P2"] = item.N17_KODAS_P2;
                    row["N17_KODAS_US"] = item.N17_KODAS_US;
                    row["N17_PAV"] = item.N17_PAV;
                    row["N17_PAVU"] = item.N17_PAVU;
                    row["N17_KODAS_KS"] = item.N17_KODAS_KS;
                    row["N17_KOD_T"] = item.N17_KOD_T;
                    row["N17_KODAS_KS1"] = item.N17_KODAS_KS1;
                    row["N17_KOD_T1"] = item.N17_KOD_T1;
                    row["N17_KODAS_KS2"] = item.N17_KODAS_KS2;
                    row["N17_KOD_T2"] = item.N17_KOD_T2;
                    row["N17_KODAS_VS"] = item.N17_KODAS_VS;
                    row["N17_KODAS_ES"] = item.N17_KODAS_ES;
                    row["N17_UZSIGUL"] = item.N17_UZSIGUL;
                    row["N17_BAZ_KIEKIS"] = item.N17_BAZ_KIEKIS;
                    row["N17_ASSEMBLY"] = item.N17_ASSEMBLY;
                    row["N17_KODAS_LS_1"] = item.N17_KODAS_LS_1;
                    row["N17_KODAS_LS_2"] = item.N17_KODAS_LS_2;
                    row["N17_KODAS_LS_3"] = item.N17_KODAS_LS_3;
                    row["N17_KODAS_LS_4"] = item.N17_KODAS_LS_4;
                    row["N17_KODAS_DS"] = item.N17_KODAS_DS;
                    row["N17_NUOL_GR"] = item.N17_NUOL_GR;
                    row["N17_GALIOJA"] = item.N17_GALIOJA;
                    row["N17_MOKESTIS"] = item.N17_MOKESTIS;
                    row["N17_TAX"] = item.N17_TAX;
                    row["N17_KODAS_KS_G"] = item.N17_KODAS_KS_G;
                    row["N17_KODAS_GS"] = item.N17_KODAS_GS;
                    row["N17_INSTR_POZ"] = item.N17_INSTR_POZ;
                    row["N17_INSTR_TIP"] = item.N17_INSTR_TIP;
                    row["N17_INSTR_VYK"] = item.N17_INSTR_VYK;
                    row["N17_INSTR_DATE"] = item.N17_INSTR_DATE;
                    row["N17_INSTR_FILE"] = item.N17_INSTR_FILE;
                    row["N17_URM_POZ"] = item.N17_URM_POZ;
                    row["N17_URM_DATEIN"] = item.N17_URM_DATEIN;
                    row["N17_URM_DATEOU"] = item.N17_URM_DATEOU;
                    row["N17_KREPS_POZ"] = item.N17_KREPS_POZ;
                    row["N17_KREPS_KTG"] = item.N17_KREPS_KTG;
                    row["N17_KREPS_MIN"] = item.N17_KREPS_MIN;
                    row["N17_GARANT_POZ"] = item.N17_GARANT_POZ;
                    row["N17_GARANT_MEN"] = item.N17_GARANT_MEN;
                    row["N17_KODAS_KS3"] = item.N17_KODAS_KS3;
                    row["N17_TEMPER_POZ"] = item.N17_TEMPER_POZ;
                    row["N17_TEMPER_MAX"] = item.N17_TEMPER_MAX;
                    row["N17_TEMPER_MIN"] = item.N17_TEMPER_MIN;
                    row["N17_TEMPER_TXT"] = item.N17_TEMPER_TXT;
                    row["N17_SERTIF_POZ"] = item.N17_SERTIF_POZ;
                    row["N17_KODAS_MS"] = item.N17_KODAS_MS;
                    row["N17_ANTKAINIS"] = item.N17_ANTKAINIS;
                    row["N17_MAX_NUOL"] = item.N17_MAX_NUOL;
                    row["N17_EX_IM_FRAC"] = item.N17_EX_IM_FRAC;
                    row["N17_G_TIME"] = item.N17_G_TIME;
                    row["N17_KODAS_OS"] = item.N17_KODAS_OS;
                    row["N17_VAZ_LAIK"] = item.N17_VAZ_LAIK;
                    row["N17_UZS_LAIK"] = item.N17_UZS_LAIK;
                    row["N17_PAP_LAIK"] = item.N17_PAP_LAIK;
                    row["N17_SAN_COST"] = item.N17_SAN_COST;
                    row["N17_UZS_COST"] = item.N17_UZS_COST;
                    row["N17_TRA_COST"] = item.N17_TRA_COST;
                    row["N17_MEN_PAV"] = item.N17_MEN_PAV;
                    row["N17_MUIT_KOD"] = item.N17_MUIT_KOD;
                    row["N17_SK_KODAS"] = item.N17_SK_KODAS;
                    row["N17_INTERNET"] = item.N17_INTERNET;
                    row["N17_DUM_POZ"] = item.N17_DUM_POZ;
                    row["N17_DUM_TIP"] = item.N17_DUM_TIP;
                    row["N17_DUM_D_IN"] = item.N17_DUM_D_IN;
                    row["N17_DUM_D_OUT"] = item.N17_DUM_D_OUT;
                    row["N17_MUITO_PROC"] = item.N17_MUITO_PROC;
                    row["N17_AKCIZO_PROC"] = item.N17_AKCIZO_PROC;
                    row["N17_PASTABOS"] = item.N17_PASTABOS;
                    row["N17_POZ_DATE"] = item.N17_POZ_DATE;
                    row["N17_BEG_DATE"] = item.N17_BEG_DATE;
                    row["N17_END_DATE"] = item.N17_END_DATE;
                    row["N17_USERIS"] = item.N17_USERIS;
                    row["N17_R_DATE"] = item.N17_R_DATE;
                    row["N17_ADD_DATE"] = item.N17_ADD_DATE;
                    row["N17_ADDUSR"] = item.N17_ADDUSR;
                    row["N17_MIN_VISO"] = item.N17_MIN_VISO;
                    row["N17_SERT_POZ"] = item.N17_SERT_POZ;
                    row["N17_KAT_POZ"] = item.N17_KAT_POZ;
                    row["N17_BROK_POZ"] = item.N17_BROK_POZ;
                    row["N17_KODAS_PS_G"] = item.N17_KODAS_PS_G;
                    row["N17_DATA_BR"] = item.N17_DATA_BR;
                    row["N17_KODAS_VS_T"] = item.N17_KODAS_VS_T;
                    row["N17_KODAS_MS_A"] = item.N17_KODAS_MS_A;
                    row["N17_KODAS_MS_M"] = item.N17_KODAS_MS_M;
                    row["N17_AR_NAUJA"] = item.N17_AR_NAUJA;
                    row["N17_DATA_NAUJA"] = item.N17_DATA_NAUJA;
                    row["N17_MIN_ANTK"] = item.N17_MIN_ANTK;
                    row["N17_KODAS_LS_5"] = item.N17_KODAS_LS_5;
                    row["N17_KODAS_LS_6"] = item.N17_KODAS_LS_6;
                    row["N17_KODAS_LS_7"] = item.N17_KODAS_LS_7;
                    row["N17_KODAS_LS_8"] = item.N17_KODAS_LS_8;
                    row["N17_MIN_ANTK_UR"] = item.N17_MIN_ANTK_UR;
                    row["N17_MIN_ANTK_UR_D"] = item.N17_MIN_ANTK_UR_D;
                    row["N17_MAX_ANTK"] = item.N17_MAX_ANTK;
                    row["N17_SVS_GALIOJA"] = item.N17_SVS_GALIOJA;
                    row["N17_SVS_GALIOJA_D"] = item.N17_SVS_GALIOJA_D;
                    row["N17_SVS_PARTIJA"] = item.N17_SVS_PARTIJA;
                    row["N17_PAV_K1"] = item.N17_PAV_K1;
                    row["N17_PAV_K2"] = item.N17_PAV_K2;
                    row["N17_PAV_K3"] = item.N17_PAV_K3;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[N17_PROD]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_N17_PROD_DataTransferFunction(List<N17_PROD> n17_PROD_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("N17_KODAS_PS");
                dt.Columns.Add("N17_TIPAS");
                dt.Columns.Add("N17_KODAS_P1");
                dt.Columns.Add("N17_KODAS_P2");
                dt.Columns.Add("N17_KODAS_US");
                dt.Columns.Add("N17_PAV");
                dt.Columns.Add("N17_PAVU");
                dt.Columns.Add("N17_KODAS_KS");
                dt.Columns.Add("N17_KOD_T");
                dt.Columns.Add("N17_KODAS_KS1");
                dt.Columns.Add("N17_KOD_T1");
                dt.Columns.Add("N17_KODAS_KS2");
                dt.Columns.Add("N17_KOD_T2");
                dt.Columns.Add("N17_KODAS_VS");
                dt.Columns.Add("N17_KODAS_ES");
                dt.Columns.Add("N17_UZSIGUL");
                dt.Columns.Add("N17_BAZ_KIEKIS");
                dt.Columns.Add("N17_ASSEMBLY");
                dt.Columns.Add("N17_KODAS_LS_1");
                dt.Columns.Add("N17_KODAS_LS_2");
                dt.Columns.Add("N17_KODAS_LS_3");
                dt.Columns.Add("N17_KODAS_LS_4");
                dt.Columns.Add("N17_KODAS_DS");
                dt.Columns.Add("N17_NUOL_GR");
                dt.Columns.Add("N17_GALIOJA");
                dt.Columns.Add("N17_MOKESTIS");
                dt.Columns.Add("N17_TAX");
                dt.Columns.Add("N17_KODAS_KS_G");
                dt.Columns.Add("N17_KODAS_GS");
                dt.Columns.Add("N17_INSTR_POZ");
                dt.Columns.Add("N17_INSTR_TIP");
                dt.Columns.Add("N17_INSTR_VYK");
                dt.Columns.Add("N17_INSTR_DATE");
                dt.Columns.Add("N17_INSTR_FILE");
                dt.Columns.Add("N17_URM_POZ");
                dt.Columns.Add("N17_URM_DATEIN");
                dt.Columns.Add("N17_URM_DATEOU");
                dt.Columns.Add("N17_KREPS_POZ");
                dt.Columns.Add("N17_KREPS_KTG");
                dt.Columns.Add("N17_KREPS_MIN");
                dt.Columns.Add("N17_GARANT_POZ");
                dt.Columns.Add("N17_GARANT_MEN");
                dt.Columns.Add("N17_KODAS_KS3");
                dt.Columns.Add("N17_TEMPER_POZ");
                dt.Columns.Add("N17_TEMPER_MAX");
                dt.Columns.Add("N17_TEMPER_MIN");
                dt.Columns.Add("N17_TEMPER_TXT");
                dt.Columns.Add("N17_SERTIF_POZ");
                dt.Columns.Add("N17_KODAS_MS");
                dt.Columns.Add("N17_ANTKAINIS");
                dt.Columns.Add("N17_MAX_NUOL");
                dt.Columns.Add("N17_EX_IM_FRAC");
                dt.Columns.Add("N17_G_TIME");
                dt.Columns.Add("N17_KODAS_OS");
                dt.Columns.Add("N17_VAZ_LAIK");
                dt.Columns.Add("N17_UZS_LAIK");
                dt.Columns.Add("N17_PAP_LAIK");
                dt.Columns.Add("N17_SAN_COST");
                dt.Columns.Add("N17_UZS_COST");
                dt.Columns.Add("N17_TRA_COST");
                dt.Columns.Add("N17_MEN_PAV");
                dt.Columns.Add("N17_MUIT_KOD");
                dt.Columns.Add("N17_SK_KODAS");
                dt.Columns.Add("N17_INTERNET");
                dt.Columns.Add("N17_DUM_POZ");
                dt.Columns.Add("N17_DUM_TIP");
                dt.Columns.Add("N17_DUM_D_IN");
                dt.Columns.Add("N17_DUM_D_OUT");
                dt.Columns.Add("N17_MUITO_PROC");
                dt.Columns.Add("N17_AKCIZO_PROC");
                dt.Columns.Add("N17_PASTABOS");
                dt.Columns.Add("N17_POZ_DATE");
                dt.Columns.Add("N17_BEG_DATE");
                dt.Columns.Add("N17_END_DATE");
                dt.Columns.Add("N17_USERIS");
                dt.Columns.Add("N17_R_DATE");
                dt.Columns.Add("N17_ADD_DATE");
                dt.Columns.Add("N17_ADDUSR");
                dt.Columns.Add("N17_MIN_VISO");
                dt.Columns.Add("N17_SERT_POZ");
                dt.Columns.Add("N17_KAT_POZ");
                dt.Columns.Add("N17_BROK_POZ");
                dt.Columns.Add("N17_KODAS_PS_G");
                dt.Columns.Add("N17_DATA_BR");
                dt.Columns.Add("N17_KODAS_VS_T");
                dt.Columns.Add("N17_KODAS_MS_A");
                dt.Columns.Add("N17_KODAS_MS_M");
                dt.Columns.Add("N17_AR_NAUJA");
                dt.Columns.Add("N17_DATA_NAUJA");
                dt.Columns.Add("N17_MIN_ANTK");
                dt.Columns.Add("N17_KODAS_LS_5");
                dt.Columns.Add("N17_KODAS_LS_6");
                dt.Columns.Add("N17_KODAS_LS_7");
                dt.Columns.Add("N17_KODAS_LS_8");
                dt.Columns.Add("N17_MIN_ANTK_UR");
                dt.Columns.Add("N17_MIN_ANTK_UR_D");
                dt.Columns.Add("N17_MAX_ANTK");
                dt.Columns.Add("N17_SVS_GALIOJA");
                dt.Columns.Add("N17_SVS_GALIOJA_D");
                dt.Columns.Add("N17_SVS_PARTIJA");
                dt.Columns.Add("N17_PAV_K1");
                dt.Columns.Add("N17_PAV_K2");
                dt.Columns.Add("N17_PAV_K3");

                foreach (var item in n17_PROD_Temp)
                {
                    var row = dt.NewRow();

                    row["N17_KODAS_PS"] = item.N17_KODAS_PS;
                    row["N17_TIPAS"] = item.N17_TIPAS;
                    row["N17_KODAS_P1"] = item.N17_KODAS_P1;
                    row["N17_KODAS_P2"] = item.N17_KODAS_P2;
                    row["N17_KODAS_US"] = item.N17_KODAS_US;
                    row["N17_PAV"] = item.N17_PAV;
                    row["N17_PAVU"] = item.N17_PAVU;
                    row["N17_KODAS_KS"] = item.N17_KODAS_KS;
                    row["N17_KOD_T"] = item.N17_KOD_T;
                    row["N17_KODAS_KS1"] = item.N17_KODAS_KS1;
                    row["N17_KOD_T1"] = item.N17_KOD_T1;
                    row["N17_KODAS_KS2"] = item.N17_KODAS_KS2;
                    row["N17_KOD_T2"] = item.N17_KOD_T2;
                    row["N17_KODAS_VS"] = item.N17_KODAS_VS;
                    row["N17_KODAS_ES"] = item.N17_KODAS_ES;
                    row["N17_UZSIGUL"] = item.N17_UZSIGUL;
                    row["N17_BAZ_KIEKIS"] = item.N17_BAZ_KIEKIS;
                    row["N17_ASSEMBLY"] = item.N17_ASSEMBLY;
                    row["N17_KODAS_LS_1"] = item.N17_KODAS_LS_1;
                    row["N17_KODAS_LS_2"] = item.N17_KODAS_LS_2;
                    row["N17_KODAS_LS_3"] = item.N17_KODAS_LS_3;
                    row["N17_KODAS_LS_4"] = item.N17_KODAS_LS_4;
                    row["N17_KODAS_DS"] = item.N17_KODAS_DS;
                    row["N17_NUOL_GR"] = item.N17_NUOL_GR;
                    row["N17_GALIOJA"] = item.N17_GALIOJA;
                    row["N17_MOKESTIS"] = item.N17_MOKESTIS;
                    row["N17_TAX"] = item.N17_TAX;
                    row["N17_KODAS_KS_G"] = item.N17_KODAS_KS_G;
                    row["N17_KODAS_GS"] = item.N17_KODAS_GS;
                    row["N17_INSTR_POZ"] = item.N17_INSTR_POZ;
                    row["N17_INSTR_TIP"] = item.N17_INSTR_TIP;
                    row["N17_INSTR_VYK"] = item.N17_INSTR_VYK;
                    row["N17_INSTR_DATE"] = item.N17_INSTR_DATE;
                    row["N17_INSTR_FILE"] = item.N17_INSTR_FILE;
                    row["N17_URM_POZ"] = item.N17_URM_POZ;
                    row["N17_URM_DATEIN"] = item.N17_URM_DATEIN;
                    row["N17_URM_DATEOU"] = item.N17_URM_DATEOU;
                    row["N17_KREPS_POZ"] = item.N17_KREPS_POZ;
                    row["N17_KREPS_KTG"] = item.N17_KREPS_KTG;
                    row["N17_KREPS_MIN"] = item.N17_KREPS_MIN;
                    row["N17_GARANT_POZ"] = item.N17_GARANT_POZ;
                    row["N17_GARANT_MEN"] = item.N17_GARANT_MEN;
                    row["N17_KODAS_KS3"] = item.N17_KODAS_KS3;
                    row["N17_TEMPER_POZ"] = item.N17_TEMPER_POZ;
                    row["N17_TEMPER_MAX"] = item.N17_TEMPER_MAX;
                    row["N17_TEMPER_MIN"] = item.N17_TEMPER_MIN;
                    row["N17_TEMPER_TXT"] = item.N17_TEMPER_TXT;
                    row["N17_SERTIF_POZ"] = item.N17_SERTIF_POZ;
                    row["N17_KODAS_MS"] = item.N17_KODAS_MS;
                    row["N17_ANTKAINIS"] = item.N17_ANTKAINIS;
                    row["N17_MAX_NUOL"] = item.N17_MAX_NUOL;
                    row["N17_EX_IM_FRAC"] = item.N17_EX_IM_FRAC;
                    row["N17_G_TIME"] = item.N17_G_TIME;
                    row["N17_KODAS_OS"] = item.N17_KODAS_OS;
                    row["N17_VAZ_LAIK"] = item.N17_VAZ_LAIK;
                    row["N17_UZS_LAIK"] = item.N17_UZS_LAIK;
                    row["N17_PAP_LAIK"] = item.N17_PAP_LAIK;
                    row["N17_SAN_COST"] = item.N17_SAN_COST;
                    row["N17_UZS_COST"] = item.N17_UZS_COST;
                    row["N17_TRA_COST"] = item.N17_TRA_COST;
                    row["N17_MEN_PAV"] = item.N17_MEN_PAV;
                    row["N17_MUIT_KOD"] = item.N17_MUIT_KOD;
                    row["N17_SK_KODAS"] = item.N17_SK_KODAS;
                    row["N17_INTERNET"] = item.N17_INTERNET;
                    row["N17_DUM_POZ"] = item.N17_DUM_POZ;
                    row["N17_DUM_TIP"] = item.N17_DUM_TIP;
                    row["N17_DUM_D_IN"] = item.N17_DUM_D_IN;
                    row["N17_DUM_D_OUT"] = item.N17_DUM_D_OUT;
                    row["N17_MUITO_PROC"] = item.N17_MUITO_PROC;
                    row["N17_AKCIZO_PROC"] = item.N17_AKCIZO_PROC;
                    row["N17_PASTABOS"] = item.N17_PASTABOS;
                    row["N17_POZ_DATE"] = item.N17_POZ_DATE;
                    row["N17_BEG_DATE"] = item.N17_BEG_DATE;
                    row["N17_END_DATE"] = item.N17_END_DATE;
                    row["N17_USERIS"] = item.N17_USERIS;
                    row["N17_R_DATE"] = item.N17_R_DATE;
                    row["N17_ADD_DATE"] = item.N17_ADD_DATE;
                    row["N17_ADDUSR"] = item.N17_ADDUSR;
                    row["N17_MIN_VISO"] = item.N17_MIN_VISO;
                    row["N17_SERT_POZ"] = item.N17_SERT_POZ;
                    row["N17_KAT_POZ"] = item.N17_KAT_POZ;
                    row["N17_BROK_POZ"] = item.N17_BROK_POZ;
                    row["N17_KODAS_PS_G"] = item.N17_KODAS_PS_G;
                    row["N17_DATA_BR"] = item.N17_DATA_BR;
                    row["N17_KODAS_VS_T"] = item.N17_KODAS_VS_T;
                    row["N17_KODAS_MS_A"] = item.N17_KODAS_MS_A;
                    row["N17_KODAS_MS_M"] = item.N17_KODAS_MS_M;
                    row["N17_AR_NAUJA"] = item.N17_AR_NAUJA;
                    row["N17_DATA_NAUJA"] = item.N17_DATA_NAUJA;
                    row["N17_MIN_ANTK"] = item.N17_MIN_ANTK;
                    row["N17_KODAS_LS_5"] = item.N17_KODAS_LS_5;
                    row["N17_KODAS_LS_6"] = item.N17_KODAS_LS_6;
                    row["N17_KODAS_LS_7"] = item.N17_KODAS_LS_7;
                    row["N17_KODAS_LS_8"] = item.N17_KODAS_LS_8;
                    row["N17_MIN_ANTK_UR"] = item.N17_MIN_ANTK_UR;
                    row["N17_MIN_ANTK_UR_D"] = item.N17_MIN_ANTK_UR_D;
                    row["N17_MAX_ANTK"] = item.N17_MAX_ANTK;
                    row["N17_SVS_GALIOJA"] = item.N17_SVS_GALIOJA;
                    row["N17_SVS_GALIOJA_D"] = item.N17_SVS_GALIOJA_D;
                    row["N17_SVS_PARTIJA"] = item.N17_SVS_PARTIJA;
                    row["N17_PAV_K1"] = item.N17_PAV_K1;
                    row["N17_PAV_K2"] = item.N17_PAV_K2;
                    row["N17_PAV_K3"] = item.N17_PAV_K3;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[N17_PROD]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static void KLP_I03_DKD_DataTransferFunction(List<I03_DKD> i03_DKD_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I03_KODAS_ZS");
                dt.Columns.Add("I03_KODAS_DH");
                dt.Columns.Add("I03_EIL_NR");
                dt.Columns.Add("I03_KODAS_SSD");
                dt.Columns.Add("I03_KODAS_SSC");
                dt.Columns.Add("I03_VAL_SUMD");
                dt.Columns.Add("I03_VAL_SUMC");
                dt.Columns.Add("I03_SUMA");
                dt.Columns.Add("I03_KODAS_IS");
                dt.Columns.Add("I03_KODAS_OS");
                dt.Columns.Add("I03_KODAS_OS_S");
                dt.Columns.Add("I03_SERIJA");
                dt.Columns.Add("I03_ADDUSR");
                dt.Columns.Add("I03_USERIS");
                dt.Columns.Add("I03_R_DATE");
                dt.Columns.Add("I03_DIM01");
                dt.Columns.Add("I03_DIM02");
                dt.Columns.Add("I03_DIM03");
                dt.Columns.Add("I03_DIM04");
                dt.Columns.Add("I03_DIM05");
                dt.Columns.Add("I03_DIM06");
                dt.Columns.Add("I03_DIM07");
                dt.Columns.Add("I03_DIM08");
                dt.Columns.Add("I03_DIM09");
                dt.Columns.Add("I03_DIM10");
                dt.Columns.Add("I03_DIM11");
                dt.Columns.Add("I03_DIM12");
                dt.Columns.Add("I03_DIM13");
                dt.Columns.Add("I03_DIM14");
                dt.Columns.Add("I03_DIM15");

                foreach (var item in i03_DKD_Temp)
                {
                    var row = dt.NewRow();

                    row["I03_KODAS_ZS"] = item.I03_KODAS_ZS;
                    row["I03_KODAS_DH"] = item.I03_KODAS_DH;
                    row["I03_EIL_NR"] = item.I03_EIL_NR;
                    row["I03_KODAS_SSD"] = item.I03_KODAS_SSD;
                    row["I03_KODAS_SSC"] = item.I03_KODAS_SSC;
                    row["I03_VAL_SUMD"] = item.I03_VAL_SUMD;
                    row["I03_VAL_SUMC"] = item.I03_VAL_SUMC;
                    row["I03_SUMA"] = item.I03_SUMA;
                    row["I03_KODAS_IS"] = item.I03_KODAS_IS;
                    row["I03_KODAS_OS"] = item.I03_KODAS_OS;
                    row["I03_KODAS_OS_S"] = item.I03_KODAS_OS_S;
                    row["I03_SERIJA"] = item.I03_SERIJA;
                    row["I03_ADDUSR"] = item.I03_ADDUSR;
                    row["I03_USERIS"] = item.I03_USERIS;
                    row["I03_R_DATE"] = item.I03_R_DATE;
                    row["I03_DIM01"] = item.I03_DIM01;
                    row["I03_DIM02"] = item.I03_DIM02;
                    row["I03_DIM03"] = item.I03_DIM03;
                    row["I03_DIM04"] = item.I03_DIM04;
                    row["I03_DIM05"] = item.I03_DIM05;
                    row["I03_DIM06"] = item.I03_DIM06;
                    row["I03_DIM07"] = item.I03_DIM07;
                    row["I03_DIM08"] = item.I03_DIM08;
                    row["I03_DIM09"] = item.I03_DIM09;
                    row["I03_DIM10"] = item.I03_DIM10;
                    row["I03_DIM11"] = item.I03_DIM11;
                    row["I03_DIM12"] = item.I03_DIM12;
                    row["I03_DIM13"] = item.I03_DIM13;
                    row["I03_DIM14"] = item.I03_DIM14;
                    row["I03_DIM15"] = item.I03_DIM15;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[I03_DKD]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_I03_DKD_DataTransferFunction(List<I03_DKD> i03_DKD_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I03_KODAS_ZS");
                dt.Columns.Add("I03_KODAS_DH");
                dt.Columns.Add("I03_EIL_NR");
                dt.Columns.Add("I03_KODAS_SSD");
                dt.Columns.Add("I03_KODAS_SSC");
                dt.Columns.Add("I03_VAL_SUMD");
                dt.Columns.Add("I03_VAL_SUMC");
                dt.Columns.Add("I03_SUMA");
                dt.Columns.Add("I03_KODAS_IS");
                dt.Columns.Add("I03_KODAS_OS");
                dt.Columns.Add("I03_KODAS_OS_S");
                dt.Columns.Add("I03_SERIJA");
                dt.Columns.Add("I03_ADDUSR");
                dt.Columns.Add("I03_USERIS");
                dt.Columns.Add("I03_R_DATE");
                dt.Columns.Add("I03_DIM01");
                dt.Columns.Add("I03_DIM02");
                dt.Columns.Add("I03_DIM03");
                dt.Columns.Add("I03_DIM04");
                dt.Columns.Add("I03_DIM05");
                dt.Columns.Add("I03_DIM06");
                dt.Columns.Add("I03_DIM07");
                dt.Columns.Add("I03_DIM08");
                dt.Columns.Add("I03_DIM09");
                dt.Columns.Add("I03_DIM10");
                dt.Columns.Add("I03_DIM11");
                dt.Columns.Add("I03_DIM12");
                dt.Columns.Add("I03_DIM13");
                dt.Columns.Add("I03_DIM14");
                dt.Columns.Add("I03_DIM15");

                foreach (var item in i03_DKD_Temp)
                {
                    var row = dt.NewRow();

                    row["I03_KODAS_ZS"] = item.I03_KODAS_ZS;
                    row["I03_KODAS_DH"] = item.I03_KODAS_DH;
                    row["I03_EIL_NR"] = item.I03_EIL_NR;
                    row["I03_KODAS_SSD"] = item.I03_KODAS_SSD;
                    row["I03_KODAS_SSC"] = item.I03_KODAS_SSC;
                    row["I03_VAL_SUMD"] = item.I03_VAL_SUMD;
                    row["I03_VAL_SUMC"] = item.I03_VAL_SUMC;
                    row["I03_SUMA"] = item.I03_SUMA;
                    row["I03_KODAS_IS"] = item.I03_KODAS_IS;
                    row["I03_KODAS_OS"] = item.I03_KODAS_OS;
                    row["I03_KODAS_OS_S"] = item.I03_KODAS_OS_S;
                    row["I03_SERIJA"] = item.I03_SERIJA;
                    row["I03_ADDUSR"] = item.I03_ADDUSR;
                    row["I03_USERIS"] = item.I03_USERIS;
                    row["I03_R_DATE"] = item.I03_R_DATE;
                    row["I03_DIM01"] = item.I03_DIM01;
                    row["I03_DIM02"] = item.I03_DIM02;
                    row["I03_DIM03"] = item.I03_DIM03;
                    row["I03_DIM04"] = item.I03_DIM04;
                    row["I03_DIM05"] = item.I03_DIM05;
                    row["I03_DIM06"] = item.I03_DIM06;
                    row["I03_DIM07"] = item.I03_DIM07;
                    row["I03_DIM08"] = item.I03_DIM08;
                    row["I03_DIM09"] = item.I03_DIM09;
                    row["I03_DIM10"] = item.I03_DIM10;
                    row["I03_DIM11"] = item.I03_DIM11;
                    row["I03_DIM12"] = item.I03_DIM12;
                    row["I03_DIM13"] = item.I03_DIM13;
                    row["I03_DIM14"] = item.I03_DIM14;
                    row["I03_DIM15"] = item.I03_DIM15;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[I03_DKD]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static void KLP_I02_DKH_DataTransferFunction(List<I02_DKH> i02_DKH_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I02_IMON_ID");
                dt.Columns.Add("I02_KODAS_DH");
                dt.Columns.Add("I02_KODAS_ZS");
                dt.Columns.Add("I02_MODUL_NR");
                dt.Columns.Add("I02_DOK_NR");
                dt.Columns.Add("I02_OP_DATA");
                dt.Columns.Add("I02_OP_APRAS");
                dt.Columns.Add("I02_GEN_POZ");
                dt.Columns.Add("I02_GEN_KARTAI");
                dt.Columns.Add("I02_GEN_DIEN");
                dt.Columns.Add("I02_PERKELTA");
                dt.Columns.Add("I02_ADDUSR");
                dt.Columns.Add("I02_USERIS");
                dt.Columns.Add("I02_R_DATE");
                dt.Columns.Add("I02_KODAS_SM");
                dt.Columns.Add("I02_KODAS_LS_1");
                dt.Columns.Add("I02_KODAS_LS_2");
                dt.Columns.Add("I02_KODAS_LS_3");
                dt.Columns.Add("I02_KODAS_LS_4");
                dt.Columns.Add("I02_KODAS_ZN");

                foreach (var item in i02_DKH_Temp)
                {
                    var row = dt.NewRow();

                    row["I02_IMON_ID"] = item.I02_IMON_ID;
                    row["I02_KODAS_DH"] = item.I02_KODAS_DH;
                    row["I02_KODAS_ZS"] = item.I02_KODAS_ZS;
                    row["I02_MODUL_NR"] = item.I02_MODUL_NR;
                    row["I02_DOK_NR"] = item.I02_DOK_NR;
                    row["I02_OP_DATA"] = item.I02_OP_DATA;
                    row["I02_OP_APRAS"] = item.I02_OP_APRAS;
                    row["I02_GEN_POZ"] = item.I02_GEN_POZ;
                    row["I02_GEN_KARTAI"] = item.I02_GEN_KARTAI;
                    row["I02_GEN_DIEN"] = item.I02_GEN_DIEN;
                    row["I02_PERKELTA"] = item.I02_PERKELTA;
                    row["I02_ADDUSR"] = item.I02_ADDUSR;
                    row["I02_USERIS"] = item.I02_USERIS;
                    row["I02_R_DATE"] = item.I02_R_DATE;
                    row["I02_KODAS_SM"] = item.I02_KODAS_SM;
                    row["I02_KODAS_LS_1"] = item.I02_KODAS_LS_1;
                    row["I02_KODAS_LS_2"] = item.I02_KODAS_LS_2;
                    row["I02_KODAS_LS_3"] = item.I02_KODAS_LS_3;
                    row["I02_KODAS_LS_4"] = item.I02_KODAS_LS_4;
                    row["I02_KODAS_ZN"] = item.I02_KODAS_ZN;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[I02_DKH]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_I02_DKH_DataTransferFunction(List<I02_DKH> i02_DKH_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I02_IMON_ID");
                dt.Columns.Add("I02_KODAS_DH");
                dt.Columns.Add("I02_KODAS_ZS");
                dt.Columns.Add("I02_MODUL_NR");
                dt.Columns.Add("I02_DOK_NR");
                dt.Columns.Add("I02_OP_DATA");
                dt.Columns.Add("I02_OP_APRAS");
                dt.Columns.Add("I02_GEN_POZ");
                dt.Columns.Add("I02_GEN_KARTAI");
                dt.Columns.Add("I02_GEN_DIEN");
                dt.Columns.Add("I02_PERKELTA");
                dt.Columns.Add("I02_ADDUSR");
                dt.Columns.Add("I02_USERIS");
                dt.Columns.Add("I02_R_DATE");
                dt.Columns.Add("I02_KODAS_SM");
                dt.Columns.Add("I02_KODAS_LS_1");
                dt.Columns.Add("I02_KODAS_LS_2");
                dt.Columns.Add("I02_KODAS_LS_3");
                dt.Columns.Add("I02_KODAS_LS_4");
                dt.Columns.Add("I02_KODAS_ZN");

                foreach (var item in i02_DKH_Temp)
                {
                    var row = dt.NewRow();

                    row["I02_IMON_ID"] = item.I02_IMON_ID;
                    row["I02_KODAS_DH"] = item.I02_KODAS_DH;
                    row["I02_KODAS_ZS"] = item.I02_KODAS_ZS;
                    row["I02_MODUL_NR"] = item.I02_MODUL_NR;
                    row["I02_DOK_NR"] = item.I02_DOK_NR;
                    row["I02_OP_DATA"] = item.I02_OP_DATA;
                    row["I02_OP_APRAS"] = item.I02_OP_APRAS;
                    row["I02_GEN_POZ"] = item.I02_GEN_POZ;
                    row["I02_GEN_KARTAI"] = item.I02_GEN_KARTAI;
                    row["I02_GEN_DIEN"] = item.I02_GEN_DIEN;
                    row["I02_PERKELTA"] = item.I02_PERKELTA;
                    row["I02_ADDUSR"] = item.I02_ADDUSR;
                    row["I02_USERIS"] = item.I02_USERIS;
                    row["I02_R_DATE"] = item.I02_R_DATE;
                    row["I02_KODAS_SM"] = item.I02_KODAS_SM;
                    row["I02_KODAS_LS_1"] = item.I02_KODAS_LS_1;
                    row["I02_KODAS_LS_2"] = item.I02_KODAS_LS_2;
                    row["I02_KODAS_LS_3"] = item.I02_KODAS_LS_3;
                    row["I02_KODAS_LS_4"] = item.I02_KODAS_LS_4;
                    row["I02_KODAS_ZN"] = item.I02_KODAS_ZN;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[I02_DKH]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static void KLP_I07_PARD_DataTransferFunction(List<I06_PARH> i06_PARH_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I07_KODAS_PO");
                dt.Columns.Add("I07_EIL_NR");
                dt.Columns.Add("I07_TIPAS");
                dt.Columns.Add("I07_KODAS");
                dt.Columns.Add("I07_PAV");
                dt.Columns.Add("I07_KODAS_TR");
                dt.Columns.Add("I07_KODAS_IS");
                dt.Columns.Add("I07_KODAS_OS");
                dt.Columns.Add("I07_KODAS_OS_C");
                dt.Columns.Add("I07_SERIJA");
                dt.Columns.Add("I07_KODAS_US");
                dt.Columns.Add("I07_KIEKIS");
                dt.Columns.Add("I07_FRAKCIJA");
                dt.Columns.Add("I07_KODAS_US_P");
                dt.Columns.Add("I07_KODAS_US_A");
                dt.Columns.Add("I07_ALT_KIEKIS");
                dt.Columns.Add("I07_ALT_FRAK");
                dt.Columns.Add("I07_VAL_KAINA");
                dt.Columns.Add("I07_SUMA_VAL");
                dt.Columns.Add("I07_KAINA_BE");
                dt.Columns.Add("I07_KAINA_SU");
                dt.Columns.Add("I07_NUOLAIDA");
                dt.Columns.Add("I07_ISLAIDU_M");
                dt.Columns.Add("I07_ISLAIDOS");
                dt.Columns.Add("I07_ISLAIDOS_PVM");
                dt.Columns.Add("I07_MUITAS_M");
                dt.Columns.Add("I07_MUITAS");
                dt.Columns.Add("I07_MUITAS_PVM");
                dt.Columns.Add("I07_AKCIZAS_M");
                dt.Columns.Add("I07_AKCIZAS");
                dt.Columns.Add("I07_AKCIZAS_PVM");
                dt.Columns.Add("I07_MOKESTIS");
                dt.Columns.Add("I07_MOKESTIS_P");
                dt.Columns.Add("I07_PVM");
                dt.Columns.Add("I07_SUMA");
                dt.Columns.Add("I07_PAR_KAINA");
                dt.Columns.Add("I07_PAR_KAINA_N");
                dt.Columns.Add("I07_MOK_SUMA");
                dt.Columns.Add("I07_SAVIKAINA");
                dt.Columns.Add("I07_GALIOJA_IKI");
                dt.Columns.Add("I07_PERKELTA");
                dt.Columns.Add("I07_ADDUSR");
                dt.Columns.Add("I07_USERIS");
                dt.Columns.Add("I07_R_DATE");
                dt.Columns.Add("I07_SERTIFIKATAS");
                dt.Columns.Add("I07_KODAS_KT");
                dt.Columns.Add("I07_KODAS_K0");
                dt.Columns.Add("I07_KODAS_KV");
                dt.Columns.Add("I07_KODAS_VZ");
                dt.Columns.Add("I07_ADD_DATE");
                dt.Columns.Add("I07_APSKRITIS");
                dt.Columns.Add("I07_SANDORIS");
                dt.Columns.Add("I07_SALYGOS");
                dt.Columns.Add("I07_RUSIS");
                dt.Columns.Add("I07_SALIS");
                dt.Columns.Add("I07_MATAS");
                dt.Columns.Add("I07_SALIS_K");
                dt.Columns.Add("I07_MASE");
                dt.Columns.Add("I07_INT_KIEKIS");
                dt.Columns.Add("I07_PVM_VAL");
                dt.Columns.Add("I07_KODAS_KS");
                dt.Columns.Add("I07_APRASYMAS1");
                dt.Columns.Add("I07_APRASYMAS2");
                dt.Columns.Add("I07_APRASYMAS3");
                dt.Columns.Add("I07_KODAS_KL");
                dt.Columns.Add("i07_pvm_skol");

                foreach (var i in i06_PARH_Temp)
                {
                    if(i.I07 != null)
                    foreach (var item in i.I07)
                    {
                        var row = dt.NewRow();

                        row["I07_KODAS_PO"] = item.I07_KODAS_PO;
                        row["I07_EIL_NR"] = item.I07_EIL_NR;
                        row["I07_TIPAS"] = item.I07_TIPAS;
                        row["I07_KODAS"] = item.I07_KODAS;
                        row["I07_PAV"] = item.I07_PAV;
                        row["I07_KODAS_TR"] = item.I07_KODAS_TR;
                        row["I07_KODAS_IS"] = item.I07_KODAS_IS;
                        row["I07_KODAS_OS"] = item.I07_KODAS_OS;
                        row["I07_KODAS_OS_C"] = item.I07_KODAS_OS_C;
                        row["I07_SERIJA"] = item.I07_SERIJA;
                        row["I07_KODAS_US"] = item.I07_KODAS_US;
                        row["I07_KIEKIS"] = item.I07_KIEKIS;
                        row["I07_FRAKCIJA"] = item.I07_FRAKCIJA;
                        row["I07_KODAS_US_P"] = item.I07_KODAS_US_P;
                        row["I07_KODAS_US_A"] = item.I07_KODAS_US_A;
                        row["I07_ALT_KIEKIS"] = item.I07_ALT_KIEKIS;
                        row["I07_ALT_FRAK"] = item.I07_ALT_FRAK;
                        row["I07_VAL_KAINA"] = item.I07_VAL_KAINA;
                        row["I07_SUMA_VAL"] = item.I07_SUMA_VAL;
                        row["I07_KAINA_BE"] = item.I07_KAINA_BE;
                        row["I07_KAINA_SU"] = item.I07_KAINA_SU;
                        row["I07_NUOLAIDA"] = item.I07_NUOLAIDA;
                        row["I07_ISLAIDU_M"] = item.I07_ISLAIDU_M;
                        row["I07_ISLAIDOS"] = item.I07_ISLAIDOS;
                        row["I07_ISLAIDOS_PVM"] = item.I07_ISLAIDOS_PVM;
                        row["I07_MUITAS_M"] = item.I07_MUITAS_M;
                        row["I07_MUITAS"] = item.I07_MUITAS;
                        row["I07_MUITAS_PVM"] = item.I07_MUITAS_PVM;
                        row["I07_AKCIZAS_M"] = item.I07_AKCIZAS_M;
                        row["I07_AKCIZAS"] = item.I07_AKCIZAS;
                        row["I07_AKCIZAS_PVM"] = item.I07_AKCIZAS_PVM;
                        row["I07_MOKESTIS"] = item.I07_MOKESTIS;
                        row["I07_MOKESTIS_P"] = item.I07_MOKESTIS_P;
                        row["I07_PVM"] = item.I07_PVM;
                        row["I07_SUMA"] = item.I07_SUMA;
                        row["I07_PAR_KAINA"] = item.I07_PAR_KAINA;
                        row["I07_PAR_KAINA_N"] = item.I07_PAR_KAINA_N;
                        row["I07_MOK_SUMA"] = item.I07_MOK_SUMA;
                        row["I07_SAVIKAINA"] = item.I07_SAVIKAINA;
                        row["I07_GALIOJA_IKI"] = item.I07_GALIOJA_IKI;
                        row["I07_PERKELTA"] = item.I07_PERKELTA;
                        row["I07_ADDUSR"] = item.I07_ADDUSR;
                        row["I07_USERIS"] = item.I07_USERIS;
                        row["I07_R_DATE"] = item.I07_R_DATE;
                        row["I07_SERTIFIKATAS"] = item.I07_SERTIFIKATAS;
                        row["I07_KODAS_KT"] = item.I07_KODAS_KT;
                        row["I07_KODAS_K0"] = item.I07_KODAS_K0;
                        row["I07_KODAS_KV"] = item.I07_KODAS_KV;
                        row["I07_KODAS_VZ"] = item.I07_KODAS_VZ;
                        row["I07_ADD_DATE"] = item.I07_ADD_DATE;
                        row["I07_APSKRITIS"] = item.I07_APSKRITIS;
                        row["I07_SANDORIS"] = item.I07_SANDORIS;
                        row["I07_SALYGOS"] = item.I07_SALYGOS;
                        row["I07_RUSIS"] = item.I07_RUSIS;
                        row["I07_SALIS"] = item.I07_SALIS;
                        row["I07_MATAS"] = item.I07_MATAS;
                        row["I07_SALIS_K"] = item.I07_SALIS_K;
                        row["I07_MASE"] = item.I07_MASE;
                        row["I07_INT_KIEKIS"] = item.I07_INT_KIEKIS;
                        row["I07_PVM_VAL"] = item.I07_PVM_VAL;
                        row["I07_KODAS_KS"] = item.I07_KODAS_KS;
                        row["I07_APRASYMAS1"] = item.I07_APRASYMAS1;
                        row["I07_APRASYMAS2"] = item.I07_APRASYMAS2;
                        row["I07_APRASYMAS3"] = item.I07_APRASYMAS3;
                        row["I07_KODAS_KL"] = item.I07_KODAS_KL;
                        row["i07_pvm_skol"] = item.i07_pvm_skol;

                        dt.Rows.Add(row);
                    }
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[I07_PARD]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_I07_PARD_DataTransferFunction(List<I06_PARH> i06_PARH_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I07_KODAS_PO");
                dt.Columns.Add("I07_EIL_NR");
                dt.Columns.Add("I07_TIPAS");
                dt.Columns.Add("I07_KODAS");
                dt.Columns.Add("I07_PAV");
                dt.Columns.Add("I07_KODAS_TR");
                dt.Columns.Add("I07_KODAS_IS");
                dt.Columns.Add("I07_KODAS_OS");
                dt.Columns.Add("I07_KODAS_OS_C");
                dt.Columns.Add("I07_SERIJA");
                dt.Columns.Add("I07_KODAS_US");
                dt.Columns.Add("I07_KIEKIS");
                dt.Columns.Add("I07_FRAKCIJA");
                dt.Columns.Add("I07_KODAS_US_P");
                dt.Columns.Add("I07_KODAS_US_A");
                dt.Columns.Add("I07_ALT_KIEKIS");
                dt.Columns.Add("I07_ALT_FRAK");
                dt.Columns.Add("I07_VAL_KAINA");
                dt.Columns.Add("I07_SUMA_VAL");
                dt.Columns.Add("I07_KAINA_BE");
                dt.Columns.Add("I07_KAINA_SU");
                dt.Columns.Add("I07_NUOLAIDA");
                dt.Columns.Add("I07_ISLAIDU_M");
                dt.Columns.Add("I07_ISLAIDOS");
                dt.Columns.Add("I07_ISLAIDOS_PVM");
                dt.Columns.Add("I07_MUITAS_M");
                dt.Columns.Add("I07_MUITAS");
                dt.Columns.Add("I07_MUITAS_PVM");
                dt.Columns.Add("I07_AKCIZAS_M");
                dt.Columns.Add("I07_AKCIZAS");
                dt.Columns.Add("I07_AKCIZAS_PVM");
                dt.Columns.Add("I07_MOKESTIS");
                dt.Columns.Add("I07_MOKESTIS_P");
                dt.Columns.Add("I07_PVM");
                dt.Columns.Add("I07_SUMA");
                dt.Columns.Add("I07_PAR_KAINA");
                dt.Columns.Add("I07_PAR_KAINA_N");
                dt.Columns.Add("I07_MOK_SUMA");
                dt.Columns.Add("I07_SAVIKAINA");
                dt.Columns.Add("I07_GALIOJA_IKI");
                dt.Columns.Add("I07_PERKELTA");
                dt.Columns.Add("I07_ADDUSR");
                dt.Columns.Add("I07_USERIS");
                dt.Columns.Add("I07_R_DATE");
                dt.Columns.Add("I07_SERTIFIKATAS");
                dt.Columns.Add("I07_KODAS_KT");
                dt.Columns.Add("I07_KODAS_K0");
                dt.Columns.Add("I07_KODAS_KV");
                dt.Columns.Add("I07_KODAS_VZ");
                dt.Columns.Add("I07_ADD_DATE");
                dt.Columns.Add("I07_APSKRITIS");
                dt.Columns.Add("I07_SANDORIS");
                dt.Columns.Add("I07_SALYGOS");
                dt.Columns.Add("I07_RUSIS");
                dt.Columns.Add("I07_SALIS");
                dt.Columns.Add("I07_MATAS");
                dt.Columns.Add("I07_SALIS_K");
                dt.Columns.Add("I07_MASE");
                dt.Columns.Add("I07_INT_KIEKIS");
                dt.Columns.Add("I07_PVM_VAL");
                dt.Columns.Add("I07_KODAS_KS");
                dt.Columns.Add("I07_APRASYMAS1");
                dt.Columns.Add("I07_APRASYMAS2");
                dt.Columns.Add("I07_APRASYMAS3");
                dt.Columns.Add("I07_KODAS_KL");
                dt.Columns.Add("i07_pvm_skol");

                foreach (var i in i06_PARH_Temp)
                {
                    if(i.I07 != null)
                    foreach (var item in i.I07)
                    {
                        var row = dt.NewRow();

                        row["I07_KODAS_PO"] = item.I07_KODAS_PO;
                        row["I07_EIL_NR"] = item.I07_EIL_NR;
                        row["I07_TIPAS"] = item.I07_TIPAS;
                        row["I07_KODAS"] = item.I07_KODAS;
                        row["I07_PAV"] = item.I07_PAV;
                        row["I07_KODAS_TR"] = item.I07_KODAS_TR;
                        row["I07_KODAS_IS"] = item.I07_KODAS_IS;
                        row["I07_KODAS_OS"] = item.I07_KODAS_OS;
                        row["I07_KODAS_OS_C"] = item.I07_KODAS_OS_C;
                        row["I07_SERIJA"] = item.I07_SERIJA;
                        row["I07_KODAS_US"] = item.I07_KODAS_US;
                        row["I07_KIEKIS"] = item.I07_KIEKIS;
                        row["I07_FRAKCIJA"] = item.I07_FRAKCIJA;
                        row["I07_KODAS_US_P"] = item.I07_KODAS_US_P;
                        row["I07_KODAS_US_A"] = item.I07_KODAS_US_A;
                        row["I07_ALT_KIEKIS"] = item.I07_ALT_KIEKIS;
                        row["I07_ALT_FRAK"] = item.I07_ALT_FRAK;
                        row["I07_VAL_KAINA"] = item.I07_VAL_KAINA;
                        row["I07_SUMA_VAL"] = item.I07_SUMA_VAL;
                        row["I07_KAINA_BE"] = item.I07_KAINA_BE;
                        row["I07_KAINA_SU"] = item.I07_KAINA_SU;
                        row["I07_NUOLAIDA"] = item.I07_NUOLAIDA;
                        row["I07_ISLAIDU_M"] = item.I07_ISLAIDU_M;
                        row["I07_ISLAIDOS"] = item.I07_ISLAIDOS;
                        row["I07_ISLAIDOS_PVM"] = item.I07_ISLAIDOS_PVM;
                        row["I07_MUITAS_M"] = item.I07_MUITAS_M;
                        row["I07_MUITAS"] = item.I07_MUITAS;
                        row["I07_MUITAS_PVM"] = item.I07_MUITAS_PVM;
                        row["I07_AKCIZAS_M"] = item.I07_AKCIZAS_M;
                        row["I07_AKCIZAS"] = item.I07_AKCIZAS;
                        row["I07_AKCIZAS_PVM"] = item.I07_AKCIZAS_PVM;
                        row["I07_MOKESTIS"] = item.I07_MOKESTIS;
                        row["I07_MOKESTIS_P"] = item.I07_MOKESTIS_P;
                        row["I07_PVM"] = item.I07_PVM;
                        row["I07_SUMA"] = item.I07_SUMA;
                        row["I07_PAR_KAINA"] = item.I07_PAR_KAINA;
                        row["I07_PAR_KAINA_N"] = item.I07_PAR_KAINA_N;
                        row["I07_MOK_SUMA"] = item.I07_MOK_SUMA;
                        row["I07_SAVIKAINA"] = item.I07_SAVIKAINA;
                        row["I07_GALIOJA_IKI"] = item.I07_GALIOJA_IKI;
                        row["I07_PERKELTA"] = item.I07_PERKELTA;
                        row["I07_ADDUSR"] = item.I07_ADDUSR;
                        row["I07_USERIS"] = item.I07_USERIS;
                        row["I07_R_DATE"] = item.I07_R_DATE;
                        row["I07_SERTIFIKATAS"] = item.I07_SERTIFIKATAS;
                        row["I07_KODAS_KT"] = item.I07_KODAS_KT;
                        row["I07_KODAS_K0"] = item.I07_KODAS_K0;
                        row["I07_KODAS_KV"] = item.I07_KODAS_KV;
                        row["I07_KODAS_VZ"] = item.I07_KODAS_VZ;
                        row["I07_ADD_DATE"] = item.I07_ADD_DATE;
                        row["I07_APSKRITIS"] = item.I07_APSKRITIS;
                        row["I07_SANDORIS"] = item.I07_SANDORIS;
                        row["I07_SALYGOS"] = item.I07_SALYGOS;
                        row["I07_RUSIS"] = item.I07_RUSIS;
                        row["I07_SALIS"] = item.I07_SALIS;
                        row["I07_MATAS"] = item.I07_MATAS;
                        row["I07_SALIS_K"] = item.I07_SALIS_K;
                        row["I07_MASE"] = item.I07_MASE;
                        row["I07_INT_KIEKIS"] = item.I07_INT_KIEKIS;
                        row["I07_PVM_VAL"] = item.I07_PVM_VAL;
                        row["I07_KODAS_KS"] = item.I07_KODAS_KS;
                        row["I07_APRASYMAS1"] = item.I07_APRASYMAS1;
                        row["I07_APRASYMAS2"] = item.I07_APRASYMAS2;
                        row["I07_APRASYMAS3"] = item.I07_APRASYMAS3;
                        row["I07_KODAS_KL"] = item.I07_KODAS_KL;
                        row["i07_pvm_skol"] = item.i07_pvm_skol;

                        dt.Rows.Add(row);
                    }
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[I07_PARD]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static void KLP_A20_PA_DataTransferFunction(List<A20_PA> a20_PA_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("A20_KODAS_LO");
                dt.Columns.Add("A20_EIL_NR");
                dt.Columns.Add("A20_PAV");
                dt.Columns.Add("A20_KODAS_BS");
                dt.Columns.Add("A20_TIPAS");
                dt.Columns.Add("A20_KODAS_LP");
                dt.Columns.Add("A20_DOK_NR");
                dt.Columns.Add("A20_KODAS_TB");
                dt.Columns.Add("A20_KODAS_IS");
                dt.Columns.Add("A20_KODAS_OS");
                dt.Columns.Add("A20_DATE_SP");
                dt.Columns.Add("A20_DATE_KR");
                dt.Columns.Add("A20_MODUL");
                dt.Columns.Add("A20_MODUL_NR");
                dt.Columns.Add("A20_SUMA");
                dt.Columns.Add("A20_LAIKAS");
                dt.Columns.Add("A20_VIDUR");
                dt.Columns.Add("A20_PERKELTA");
                dt.Columns.Add("A20_R_DATE");
                dt.Columns.Add("A20_USERIS");

                foreach (var item in a20_PA_Temp)
                {
                    var row = dt.NewRow();

                    row["A20_KODAS_LO"] = item.A20_KODAS_LO;
                    row["A20_EIL_NR"] = item.A20_EIL_NR;
                    row["A20_PAV"] = item.A20_PAV;
                    row["A20_KODAS_BS"] = item.A20_KODAS_BS;
                    row["A20_TIPAS"] = item.A20_TIPAS;
                    row["A20_KODAS_LP"] = item.A20_KODAS_LP;
                    row["A20_DOK_NR"] = item.A20_DOK_NR;
                    row["A20_KODAS_TB"] = item.A20_KODAS_TB;
                    row["A20_KODAS_IS"] = item.A20_KODAS_IS;
                    row["A20_KODAS_OS"] = item.A20_KODAS_OS;
                    row["A20_DATE_SP"] = item.A20_DATE_SP;
                    row["A20_DATE_KR"] = item.A20_DATE_KR;
                    row["A20_MODUL"] = item.A20_MODUL;
                    row["A20_MODUL_NR"] = item.A20_MODUL_NR;
                    row["A20_SUMA"] = item.A20_SUMA;
                    row["A20_LAIKAS"] = item.A20_LAIKAS;
                    row["A20_VIDUR"] = item.A20_VIDUR;
                    row["A20_PERKELTA"] = item.A20_PERKELTA;
                    row["A20_R_DATE"] = item.A20_R_DATE;
                    row["A20_USERIS"] = item.A20_USERIS;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[A20_PA]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_A20_PA_DataTransferFunction(List<A20_PA> a20_PA_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("A20_KODAS_LO");
                dt.Columns.Add("A20_EIL_NR");
                dt.Columns.Add("A20_PAV");
                dt.Columns.Add("A20_KODAS_BS");
                dt.Columns.Add("A20_TIPAS");
                dt.Columns.Add("A20_KODAS_LP");
                dt.Columns.Add("A20_DOK_NR");
                dt.Columns.Add("A20_KODAS_TB");
                dt.Columns.Add("A20_KODAS_IS");
                dt.Columns.Add("A20_KODAS_OS");
                dt.Columns.Add("A20_DATE_SP");
                dt.Columns.Add("A20_DATE_KR");
                dt.Columns.Add("A20_MODUL");
                dt.Columns.Add("A20_MODUL_NR");
                dt.Columns.Add("A20_SUMA");
                dt.Columns.Add("A20_LAIKAS");
                dt.Columns.Add("A20_VIDUR");
                dt.Columns.Add("A20_PERKELTA");
                dt.Columns.Add("A20_R_DATE");
                dt.Columns.Add("A20_USERIS");

                foreach (var item in a20_PA_Temp)
                {
                    var row = dt.NewRow();

                    row["A20_KODAS_LO"] = item.A20_KODAS_LO;
                    row["A20_EIL_NR"] = item.A20_EIL_NR;
                    row["A20_PAV"] = item.A20_PAV;
                    row["A20_KODAS_BS"] = item.A20_KODAS_BS;
                    row["A20_TIPAS"] = item.A20_TIPAS;
                    row["A20_KODAS_LP"] = item.A20_KODAS_LP;
                    row["A20_DOK_NR"] = item.A20_DOK_NR;
                    row["A20_KODAS_TB"] = item.A20_KODAS_TB;
                    row["A20_KODAS_IS"] = item.A20_KODAS_IS;
                    row["A20_KODAS_OS"] = item.A20_KODAS_OS;
                    row["A20_DATE_SP"] = item.A20_DATE_SP;
                    row["A20_DATE_KR"] = item.A20_DATE_KR;
                    row["A20_MODUL"] = item.A20_MODUL;
                    row["A20_MODUL_NR"] = item.A20_MODUL_NR;
                    row["A20_SUMA"] = item.A20_SUMA;
                    row["A20_LAIKAS"] = item.A20_LAIKAS;
                    row["A20_VIDUR"] = item.A20_VIDUR;
                    row["A20_PERKELTA"] = item.A20_PERKELTA;
                    row["A20_R_DATE"] = item.A20_R_DATE;
                    row["A20_USERIS"] = item.A20_USERIS;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[A20_PA]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static void KLP_A06_TAB_DataTransferFunction(List<A06_TAB> a06_TAB_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("A06_KODAS_TB");
                dt.Columns.Add("A06_VARDAS");
                dt.Columns.Add("A06_PAV");
                dt.Columns.Add("A06_LYTIS");
                dt.Columns.Add("A06_KODAS_VS");
                dt.Columns.Add("A06_KODAS_MS");
                dt.Columns.Add("A06_KODAS_GS");
                dt.Columns.Add("A06_KODAS_LS_1");
                dt.Columns.Add("A06_KODAS_LS_2");
                dt.Columns.Add("A06_KODAS_LS_3");
                dt.Columns.Add("A06_KODAS_LS_4");
                dt.Columns.Add("A06_IM_ID");
                dt.Columns.Add("A06_ADR1");
                dt.Columns.Add("A06_ADR2");
                dt.Columns.Add("A06_ADR3");
                dt.Columns.Add("A06_PAS_NR");
                dt.Columns.Add("A06_SOD_NR");
                dt.Columns.Add("A06_APDR_NR");
                dt.Columns.Add("A06_KODAS_IS");
                dt.Columns.Add("A06_KODAS_SS");
                dt.Columns.Add("A06_AVANSAS");
                dt.Columns.Add("A06_ZML_NUO");
                dt.Columns.Add("A06_ZML_NUOP");
                dt.Columns.Add("A06_ZML_IKI");
                dt.Columns.Add("A06_ZML_IKIP");
                dt.Columns.Add("A06_PASTABOS");
                dt.Columns.Add("A06_USERIS");
                dt.Columns.Add("A06_R_DATE");
                dt.Columns.Add("A06_GIM_DATA");
                dt.Columns.Add("A06_STAZAS");
                dt.Columns.Add("A06_SEIMA");
                dt.Columns.Add("A06_KODAS_OS_C");
                dt.Columns.Add("A06_SERIJA");
                dt.Columns.Add("A06_KODAS_SM");
                dt.Columns.Add("A06_REZERVAS");
                dt.Columns.Add("A06_SAVIVALD");
                dt.Columns.Add("A06_SAVIVALD_G");
                dt.Columns.Add("A06_KODAS_4A");
                dt.Columns.Add("A06_KODAS_LS_5");
                dt.Columns.Add("A06_KODAS_LS_6");
                dt.Columns.Add("A06_KODAS_LS_7");
                dt.Columns.Add("A06_KODAS_LS_8");
                dt.Columns.Add("A06_SALIS");
                dt.Columns.Add("a06_aprasymas1");
                dt.Columns.Add("a06_aprasymas2");
                dt.Columns.Add("a06_aprasymas3");
                dt.Columns.Add("a06_aprasymas4");
                dt.Columns.Add("a06_aprasymas5");
                dt.Columns.Add("a06_aprasymas6");

                foreach (var item in a06_TAB_Temp)
                {
                    var row = dt.NewRow();

                    row["A06_KODAS_TB"] = item.A06_KODAS_TB;
                    row["A06_VARDAS"] = item.A06_VARDAS;
                    row["A06_PAV"] = item.A06_PAV;
                    row["A06_LYTIS"] = item.A06_LYTIS;
                    row["A06_KODAS_VS"] = item.A06_KODAS_VS;
                    row["A06_KODAS_MS"] = item.A06_KODAS_MS;
                    row["A06_KODAS_GS"] = item.A06_KODAS_GS;
                    row["A06_KODAS_LS_1"] = item.A06_KODAS_LS_1;
                    row["A06_KODAS_LS_2"] = item.A06_KODAS_LS_2;
                    row["A06_KODAS_LS_3"] = item.A06_KODAS_LS_3;
                    row["A06_KODAS_LS_4"] = item.A06_KODAS_LS_4;
                    row["A06_IM_ID"] = item.A06_IM_ID;
                    row["A06_ADR1"] = item.A06_ADR1;
                    row["A06_ADR2"] = item.A06_ADR2;
                    row["A06_ADR3"] = item.A06_ADR3;
                    row["A06_PAS_NR"] = item.A06_PAS_NR;
                    row["A06_SOD_NR"] = item.A06_SOD_NR;
                    row["A06_APDR_NR"] = item.A06_APDR_NR;
                    row["A06_KODAS_IS"] = item.A06_KODAS_IS;
                    row["A06_KODAS_SS"] = item.A06_KODAS_SS;
                    row["A06_AVANSAS"] = item.A06_AVANSAS;
                    row["A06_ZML_NUO"] = item.A06_ZML_NUO;
                    row["A06_ZML_NUOP"] = item.A06_ZML_NUOP;
                    row["A06_ZML_IKI"] = item.A06_ZML_IKI;
                    row["A06_ZML_IKIP"] = item.A06_ZML_IKIP;
                    row["A06_PASTABOS"] = item.A06_PASTABOS;
                    row["A06_USERIS"] = item.A06_USERIS;
                    row["A06_R_DATE"] = item.A06_R_DATE;
                    row["A06_GIM_DATA"] = item.A06_GIM_DATA;
                    row["A06_STAZAS"] = item.A06_STAZAS;
                    row["A06_SEIMA"] = item.A06_SEIMA;
                    row["A06_KODAS_OS_C"] = item.A06_KODAS_OS_C;
                    row["A06_SERIJA"] = item.A06_SERIJA;
                    row["A06_KODAS_SM"] = item.A06_KODAS_SM;
                    row["A06_REZERVAS"] = item.A06_REZERVAS;
                    row["A06_SAVIVALD"] = item.A06_SAVIVALD;
                    row["A06_SAVIVALD_G"] = item.A06_SAVIVALD_G;
                    row["A06_KODAS_4A"] = item.A06_KODAS_4A;
                    row["A06_KODAS_LS_5"] = item.A06_KODAS_LS_5;
                    row["A06_KODAS_LS_6"] = item.A06_KODAS_LS_6;
                    row["A06_KODAS_LS_7"] = item.A06_KODAS_LS_7;
                    row["A06_KODAS_LS_8"] = item.A06_KODAS_LS_8;
                    row["A06_SALIS"] = item.A06_SALIS;
                    row["a06_aprasymas1"] = item.a06_aprasymas1;
                    row["a06_aprasymas2"] = item.a06_aprasymas2;
                    row["a06_aprasymas3"] = item.a06_aprasymas3;
                    row["a06_aprasymas4"] = item.a06_aprasymas4;
                    row["a06_aprasymas5"] = item.a06_aprasymas5;
                    row["a06_aprasymas6"] = item.a06_aprasymas6;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[A06_TAB]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_A06_TAB_DataTransferFunction(List<A06_TAB> a06_TAB_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("A06_KODAS_TB");
                dt.Columns.Add("A06_VARDAS");
                dt.Columns.Add("A06_PAV");
                dt.Columns.Add("A06_LYTIS");
                dt.Columns.Add("A06_KODAS_VS");
                dt.Columns.Add("A06_KODAS_MS");
                dt.Columns.Add("A06_KODAS_GS");
                dt.Columns.Add("A06_KODAS_LS_1");
                dt.Columns.Add("A06_KODAS_LS_2");
                dt.Columns.Add("A06_KODAS_LS_3");
                dt.Columns.Add("A06_KODAS_LS_4");
                dt.Columns.Add("A06_IM_ID");
                dt.Columns.Add("A06_ADR1");
                dt.Columns.Add("A06_ADR2");
                dt.Columns.Add("A06_ADR3");
                dt.Columns.Add("A06_PAS_NR");
                dt.Columns.Add("A06_SOD_NR");
                dt.Columns.Add("A06_APDR_NR");
                dt.Columns.Add("A06_KODAS_IS");
                dt.Columns.Add("A06_KODAS_SS");
                dt.Columns.Add("A06_AVANSAS");
                dt.Columns.Add("A06_ZML_NUO");
                dt.Columns.Add("A06_ZML_NUOP");
                dt.Columns.Add("A06_ZML_IKI");
                dt.Columns.Add("A06_ZML_IKIP");
                dt.Columns.Add("A06_PASTABOS");
                dt.Columns.Add("A06_USERIS");
                dt.Columns.Add("A06_R_DATE");
                dt.Columns.Add("A06_GIM_DATA");
                dt.Columns.Add("A06_STAZAS");
                dt.Columns.Add("A06_SEIMA");
                dt.Columns.Add("A06_KODAS_OS_C");
                dt.Columns.Add("A06_SERIJA");
                dt.Columns.Add("A06_KODAS_SM");
                dt.Columns.Add("A06_REZERVAS");
                dt.Columns.Add("A06_SAVIVALD");
                dt.Columns.Add("A06_SAVIVALD_G");
                dt.Columns.Add("A06_KODAS_4A");
                dt.Columns.Add("A06_KODAS_LS_5");
                dt.Columns.Add("A06_KODAS_LS_6");
                dt.Columns.Add("A06_KODAS_LS_7");
                dt.Columns.Add("A06_KODAS_LS_8");
                dt.Columns.Add("A06_SALIS");
                dt.Columns.Add("a06_aprasymas1");
                dt.Columns.Add("a06_aprasymas2");
                dt.Columns.Add("a06_aprasymas3");
                dt.Columns.Add("a06_aprasymas4");
                dt.Columns.Add("a06_aprasymas5");
                dt.Columns.Add("a06_aprasymas6");

                foreach (var item in a06_TAB_Temp)
                {
                    var row = dt.NewRow();

                    row["A06_KODAS_TB"] = item.A06_KODAS_TB;
                    row["A06_VARDAS"] = item.A06_VARDAS;
                    row["A06_PAV"] = item.A06_PAV;
                    row["A06_LYTIS"] = item.A06_LYTIS;
                    row["A06_KODAS_VS"] = item.A06_KODAS_VS;
                    row["A06_KODAS_MS"] = item.A06_KODAS_MS;
                    row["A06_KODAS_GS"] = item.A06_KODAS_GS;
                    row["A06_KODAS_LS_1"] = item.A06_KODAS_LS_1;
                    row["A06_KODAS_LS_2"] = item.A06_KODAS_LS_2;
                    row["A06_KODAS_LS_3"] = item.A06_KODAS_LS_3;
                    row["A06_KODAS_LS_4"] = item.A06_KODAS_LS_4;
                    row["A06_IM_ID"] = item.A06_IM_ID;
                    row["A06_ADR1"] = item.A06_ADR1;
                    row["A06_ADR2"] = item.A06_ADR2;
                    row["A06_ADR3"] = item.A06_ADR3;
                    row["A06_PAS_NR"] = item.A06_PAS_NR;
                    row["A06_SOD_NR"] = item.A06_SOD_NR;
                    row["A06_APDR_NR"] = item.A06_APDR_NR;
                    row["A06_KODAS_IS"] = item.A06_KODAS_IS;
                    row["A06_KODAS_SS"] = item.A06_KODAS_SS;
                    row["A06_AVANSAS"] = item.A06_AVANSAS;
                    row["A06_ZML_NUO"] = item.A06_ZML_NUO;
                    row["A06_ZML_NUOP"] = item.A06_ZML_NUOP;
                    row["A06_ZML_IKI"] = item.A06_ZML_IKI;
                    row["A06_ZML_IKIP"] = item.A06_ZML_IKIP;
                    row["A06_PASTABOS"] = item.A06_PASTABOS;
                    row["A06_USERIS"] = item.A06_USERIS;
                    row["A06_R_DATE"] = item.A06_R_DATE;
                    row["A06_GIM_DATA"] = item.A06_GIM_DATA;
                    row["A06_STAZAS"] = item.A06_STAZAS;
                    row["A06_SEIMA"] = item.A06_SEIMA;
                    row["A06_KODAS_OS_C"] = item.A06_KODAS_OS_C;
                    row["A06_SERIJA"] = item.A06_SERIJA;
                    row["A06_KODAS_SM"] = item.A06_KODAS_SM;
                    row["A06_REZERVAS"] = item.A06_REZERVAS;
                    row["A06_SAVIVALD"] = item.A06_SAVIVALD;
                    row["A06_SAVIVALD_G"] = item.A06_SAVIVALD_G;
                    row["A06_KODAS_4A"] = item.A06_KODAS_4A;
                    row["A06_KODAS_LS_5"] = item.A06_KODAS_LS_5;
                    row["A06_KODAS_LS_6"] = item.A06_KODAS_LS_6;
                    row["A06_KODAS_LS_7"] = item.A06_KODAS_LS_7;
                    row["A06_KODAS_LS_8"] = item.A06_KODAS_LS_8;
                    row["A06_SALIS"] = item.A06_SALIS;
                    row["a06_aprasymas1"] = item.a06_aprasymas1;
                    row["a06_aprasymas2"] = item.a06_aprasymas2;
                    row["a06_aprasymas3"] = item.a06_aprasymas3;
                    row["a06_aprasymas4"] = item.a06_aprasymas4;
                    row["a06_aprasymas5"] = item.a06_aprasymas5;
                    row["a06_aprasymas6"] = item.a06_aprasymas6;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[A06_TAB]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static void KLP_N01_ACCT_DataTransferFunction(List<N01_ACCT> n01_ACCT_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("N01_KODAS_SS");
                dt.Columns.Add("N01_PAV");
                dt.Columns.Add("N01_PAV_U");
                dt.Columns.Add("N01_LYGIS");
                dt.Columns.Add("N01_TIPAS");
                dt.Columns.Add("N01_TEVAS");
                dt.Columns.Add("N01_SASK_TIPAS");
                dt.Columns.Add("N01_BANK");
                dt.Columns.Add("N01_DOK_KONTR");
                dt.Columns.Add("N01_KODAS_VL");
                dt.Columns.Add("N01_POZ_DATE");
                dt.Columns.Add("N01_BEG_DATE");
                dt.Columns.Add("N01_END_DATE");
                dt.Columns.Add("N01_ADDUSR");
                dt.Columns.Add("N01_USERIS");
                dt.Columns.Add("N01_R_DATE");
                dt.Columns.Add("N01_KODAS_BT");
                dt.Columns.Add("N01_KODAS_LS");
                dt.Columns.Add("N01_KODAS_LS_2");
                dt.Columns.Add("N01_KODAS_LS_3");
                dt.Columns.Add("N01_KODAS_LS_4");
                dt.Columns.Add("N01_KODAS_CC");

                foreach (var item in n01_ACCT_Temp)
                {
                    var row = dt.NewRow();

                    row["N01_KODAS_SS"] = item.N01_KODAS_SS;
                    row["N01_PAV"] = item.N01_PAV;
                    row["N01_PAV_U"] = item.N01_PAV_U;
                    row["N01_LYGIS"] = item.N01_LYGIS;
                    row["N01_TIPAS"] = item.N01_TIPAS;
                    row["N01_TEVAS"] = item.N01_TEVAS;
                    row["N01_SASK_TIPAS"] = item.N01_SASK_TIPAS;
                    row["N01_BANK"] = item.N01_BANK;
                    row["N01_DOK_KONTR"] = item.N01_DOK_KONTR;
                    row["N01_KODAS_VL"] = item.N01_KODAS_VL;
                    row["N01_POZ_DATE"] = item.N01_POZ_DATE;
                    row["N01_BEG_DATE"] = item.N01_BEG_DATE;
                    row["N01_END_DATE"] = item.N01_END_DATE;
                    row["N01_ADDUSR"] = item.N01_ADDUSR;
                    row["N01_USERIS"] = item.N01_USERIS;
                    row["N01_R_DATE"] = item.N01_R_DATE;
                    row["N01_KODAS_BT"] = item.N01_KODAS_BT;
                    row["N01_KODAS_LS"] = item.N01_KODAS_LS;
                    row["N01_KODAS_LS_2"] = item.N01_KODAS_LS_2;
                    row["N01_KODAS_LS_3"] = item.N01_KODAS_LS_3;
                    row["N01_KODAS_LS_4"] = item.N01_KODAS_LS_4;
                    row["N01_KODAS_CC"] = item.N01_KODAS_CC;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[N01_ACCT]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_N01_ACCT_DataTransferFunction(List<N01_ACCT> n01_ACCT_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
           //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("N01_KODAS_SS");
                dt.Columns.Add("N01_PAV");
                dt.Columns.Add("N01_PAV_U");
                dt.Columns.Add("N01_LYGIS");
                dt.Columns.Add("N01_TIPAS");
                dt.Columns.Add("N01_TEVAS");
                dt.Columns.Add("N01_SASK_TIPAS");
                dt.Columns.Add("N01_BANK");
                dt.Columns.Add("N01_DOK_KONTR");
                dt.Columns.Add("N01_KODAS_VL");
                dt.Columns.Add("N01_POZ_DATE");
                dt.Columns.Add("N01_BEG_DATE");
                dt.Columns.Add("N01_END_DATE");
                dt.Columns.Add("N01_ADDUSR");
                dt.Columns.Add("N01_USERIS");
                dt.Columns.Add("N01_R_DATE");
                dt.Columns.Add("N01_KODAS_BT");
                dt.Columns.Add("N01_KODAS_LS");
                dt.Columns.Add("N01_KODAS_LS_2");
                dt.Columns.Add("N01_KODAS_LS_3");
                dt.Columns.Add("N01_KODAS_LS_4");
                dt.Columns.Add("N01_KODAS_CC");

                foreach (var item in n01_ACCT_Temp)
                {
                    var row = dt.NewRow();

                    row["N01_KODAS_SS"] = item.N01_KODAS_SS;
                    row["N01_PAV"] = item.N01_PAV;
                    row["N01_PAV_U"] = item.N01_PAV_U;
                    row["N01_LYGIS"] = item.N01_LYGIS;
                    row["N01_TIPAS"] = item.N01_TIPAS;
                    row["N01_TEVAS"] = item.N01_TEVAS;
                    row["N01_SASK_TIPAS"] = item.N01_SASK_TIPAS;
                    row["N01_BANK"] = item.N01_BANK;
                    row["N01_DOK_KONTR"] = item.N01_DOK_KONTR;
                    row["N01_KODAS_VL"] = item.N01_KODAS_VL;
                    row["N01_POZ_DATE"] = item.N01_POZ_DATE;
                    row["N01_BEG_DATE"] = item.N01_BEG_DATE;
                    row["N01_END_DATE"] = item.N01_END_DATE;
                    row["N01_ADDUSR"] = item.N01_ADDUSR;
                    row["N01_USERIS"] = item.N01_USERIS;
                    row["N01_R_DATE"] = item.N01_R_DATE;
                    row["N01_KODAS_BT"] = item.N01_KODAS_BT;
                    row["N01_KODAS_LS"] = item.N01_KODAS_LS;
                    row["N01_KODAS_LS_2"] = item.N01_KODAS_LS_2;
                    row["N01_KODAS_LS_3"] = item.N01_KODAS_LS_3;
                    row["N01_KODAS_LS_4"] = item.N01_KODAS_LS_4;
                    row["N01_KODAS_CC"] = item.N01_KODAS_CC;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[N01_ACCT]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static void KLP_I04_ATH_DataTransferFunction(List<I04_ATH> i04_ATH_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
            //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I04_KODAS_CH");
                dt.Columns.Add("I04_DOK_NR");
                dt.Columns.Add("I04_OP_RUSIS");
                dt.Columns.Add("I04_OP_TIPAS");
                dt.Columns.Add("I04_OP_STORNO");
                dt.Columns.Add("I04_OP_DATA");
                dt.Columns.Add("I04_KODAS_SS");
                dt.Columns.Add("I04_MOKETOJAS");
                dt.Columns.Add("I04_KODAS_KS");
                dt.Columns.Add("I04_PAV");
                dt.Columns.Add("I04_ADR");
                dt.Columns.Add("I04_ATSTOVAS");
                dt.Columns.Add("I04_KODAS_VS");
                dt.Columns.Add("I04_SUMA");
                dt.Columns.Add("I04_SUMA_DSK");
                dt.Columns.Add("I04_SUMA_PLK");
                dt.Columns.Add("I04_PASTABOS");
                dt.Columns.Add("I04_PERKELTA");
                dt.Columns.Add("I04_IMP_EXP");
                dt.Columns.Add("I04_KODAS_VL");
                dt.Columns.Add("I04_SUMA_VAL");
                dt.Columns.Add("I04_KOEF");
                dt.Columns.Add("I04_USERIS");
                dt.Columns.Add("I04_R_DATE");
                dt.Columns.Add("I04_ADDUSR");
                dt.Columns.Add("I04_KODAS_SM");
                dt.Columns.Add("I04_APRASYMAS");
                dt.Columns.Add("I04_SUMA_PER");
                dt.Columns.Add("I04_SUMA_WK");
                dt.Columns.Add("I04_KODAS_LS_1");
                dt.Columns.Add("I04_KODAS_LS_2");
                dt.Columns.Add("I04_KODAS_LS_3");
                dt.Columns.Add("I04_KODAS_LS_4");
                dt.Columns.Add("I04_KODAS_ZN");
                dt.Columns.Add("I04_BUSENA");

                foreach (var item in i04_ATH_Temp)
                {
                    var row = dt.NewRow();

                    row["I04_KODAS_CH"] = item.I04_KODAS_CH;
                    row["I04_DOK_NR"] = item.I04_DOK_NR;
                    row["I04_OP_RUSIS"] = item.I04_OP_RUSIS;
                    row["I04_OP_TIPAS"] = item.I04_OP_TIPAS;
                    row["I04_OP_STORNO"] = item.I04_OP_STORNO;
                    row["I04_OP_DATA"] = item.I04_OP_DATA;
                    row["I04_KODAS_SS"] = item.I04_KODAS_SS;
                    row["I04_MOKETOJAS"] = item.I04_MOKETOJAS;
                    row["I04_KODAS_KS"] = item.I04_KODAS_KS;
                    row["I04_PAV"] = item.I04_PAV;
                    row["I04_ADR"] = item.I04_ADR;
                    row["I04_ATSTOVAS"] = item.I04_ATSTOVAS;
                    row["I04_KODAS_VS"] = item.I04_KODAS_VS;
                    row["I04_SUMA"] = item.I04_SUMA;
                    row["I04_SUMA_DSK"] = item.I04_SUMA_DSK;
                    row["I04_SUMA_PLK"] = item.I04_SUMA_PLK;
                    row["I04_PASTABOS"] = item.I04_PASTABOS;
                    row["I04_PERKELTA"] = item.I04_PERKELTA;
                    row["I04_IMP_EXP"] = item.I04_IMP_EXP;
                    row["I04_KODAS_VL"] = item.I04_KODAS_VL;
                    row["I04_SUMA_VAL"] = item.I04_SUMA_VAL;
                    row["I04_KOEF"] = item.I04_KOEF;
                    row["I04_USERIS"] = item.I04_USERIS;
                    row["I04_R_DATE"] = item.I04_R_DATE;
                    row["I04_ADDUSR"] = item.I04_ADDUSR;
                    row["I04_KODAS_SM"] = item.I04_KODAS_SM;
                    row["I04_APRASYMAS"] = item.I04_APRASYMAS;
                    row["I04_SUMA_PER"] = item.I04_SUMA_PER;
                    row["I04_SUMA_WK"] = item.I04_SUMA_WK;
                    row["I04_KODAS_LS_1"] = (item.I04_KODAS_LS_1 == null) ? "" : item.I04_KODAS_LS_1;
                    row["I04_KODAS_LS_2"] = (item.I04_KODAS_LS_2 == null) ? "" : item.I04_KODAS_LS_2;
                    row["I04_KODAS_LS_3"] = (item.I04_KODAS_LS_3 == null) ? "" : item.I04_KODAS_LS_3;
                    row["I04_KODAS_LS_4"] = (item.I04_KODAS_LS_4 == null) ? "" : item.I04_KODAS_LS_4;
                    row["I04_KODAS_ZN"] = (item.I04_KODAS_ZN == null) ? "" : item.I04_KODAS_ZN;
                    row["I04_BUSENA"] = item.I04_BUSENA;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[I04_ATH]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_I04_ATH_DataTransferFunction(List<I04_ATH> i04_ATH_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
            //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I04_KODAS_CH");
                dt.Columns.Add("I04_DOK_NR");
                dt.Columns.Add("I04_OP_RUSIS");
                dt.Columns.Add("I04_OP_TIPAS");
                dt.Columns.Add("I04_OP_STORNO");
                dt.Columns.Add("I04_OP_DATA");
                dt.Columns.Add("I04_KODAS_SS");
                dt.Columns.Add("I04_MOKETOJAS");
                dt.Columns.Add("I04_KODAS_KS");
                dt.Columns.Add("I04_PAV");
                dt.Columns.Add("I04_ADR");
                dt.Columns.Add("I04_ATSTOVAS");
                dt.Columns.Add("I04_KODAS_VS");
                dt.Columns.Add("I04_SUMA");
                dt.Columns.Add("I04_SUMA_DSK");
                dt.Columns.Add("I04_SUMA_PLK");
                dt.Columns.Add("I04_PASTABOS");
                dt.Columns.Add("I04_PERKELTA");
                dt.Columns.Add("I04_IMP_EXP");
                dt.Columns.Add("I04_KODAS_VL");
                dt.Columns.Add("I04_SUMA_VAL");
                dt.Columns.Add("I04_KOEF");
                dt.Columns.Add("I04_USERIS");
                dt.Columns.Add("I04_R_DATE");
                dt.Columns.Add("I04_ADDUSR");
                dt.Columns.Add("I04_KODAS_SM");
                dt.Columns.Add("I04_APRASYMAS");
                dt.Columns.Add("I04_SUMA_PER");
                dt.Columns.Add("I04_SUMA_WK");
                dt.Columns.Add("I04_KODAS_LS_1");
                dt.Columns.Add("I04_KODAS_LS_2");
                dt.Columns.Add("I04_KODAS_LS_3");
                dt.Columns.Add("I04_KODAS_LS_4");
                dt.Columns.Add("I04_KODAS_ZN");
                dt.Columns.Add("I04_BUSENA");

                foreach (var item in i04_ATH_Temp)
                {
                    var row = dt.NewRow();

                    row["I04_KODAS_CH"] = item.I04_KODAS_CH;
                    row["I04_DOK_NR"] = item.I04_DOK_NR;
                    row["I04_OP_RUSIS"] = item.I04_OP_RUSIS;
                    row["I04_OP_TIPAS"] = item.I04_OP_TIPAS;
                    row["I04_OP_STORNO"] = item.I04_OP_STORNO;
                    row["I04_OP_DATA"] = item.I04_OP_DATA;
                    row["I04_KODAS_SS"] = item.I04_KODAS_SS;
                    row["I04_MOKETOJAS"] = item.I04_MOKETOJAS;
                    row["I04_KODAS_KS"] = item.I04_KODAS_KS;
                    row["I04_PAV"] = item.I04_PAV;
                    row["I04_ADR"] = item.I04_ADR;
                    row["I04_ATSTOVAS"] = item.I04_ATSTOVAS;
                    row["I04_KODAS_VS"] = item.I04_KODAS_VS;
                    row["I04_SUMA"] = item.I04_SUMA;
                    row["I04_SUMA_DSK"] = item.I04_SUMA_DSK;
                    row["I04_SUMA_PLK"] = item.I04_SUMA_PLK;
                    row["I04_PASTABOS"] = item.I04_PASTABOS;
                    row["I04_PERKELTA"] = item.I04_PERKELTA;
                    row["I04_IMP_EXP"] = item.I04_IMP_EXP;
                    row["I04_KODAS_VL"] = item.I04_KODAS_VL;
                    row["I04_SUMA_VAL"] = item.I04_SUMA_VAL;
                    row["I04_KOEF"] = item.I04_KOEF;
                    row["I04_USERIS"] = item.I04_USERIS;
                    row["I04_R_DATE"] = item.I04_R_DATE;
                    row["I04_ADDUSR"] = item.I04_ADDUSR;
                    row["I04_KODAS_SM"] = item.I04_KODAS_SM;
                    row["I04_APRASYMAS"] = item.I04_APRASYMAS;
                    row["I04_SUMA_PER"] = item.I04_SUMA_PER;
                    row["I04_SUMA_WK"] = item.I04_SUMA_WK;
                    row["I04_KODAS_LS_1"] = (item.I04_KODAS_LS_1 == null) ? "" : item.I04_KODAS_LS_1;
                    row["I04_KODAS_LS_2"] = (item.I04_KODAS_LS_2 == null) ? "" : item.I04_KODAS_LS_2;
                    row["I04_KODAS_LS_3"] = (item.I04_KODAS_LS_3 == null) ? "" : item.I04_KODAS_LS_3;
                    row["I04_KODAS_LS_4"] = (item.I04_KODAS_LS_4 == null) ? "" : item.I04_KODAS_LS_4;
                    row["I04_KODAS_ZN"] = (item.I04_KODAS_ZN == null) ? "" : item.I04_KODAS_ZN;
                    row["I04_BUSENA"] = item.I04_BUSENA;

                    dt.Rows.Add(row);
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[I04_ATH]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static void KLP_I05_ATD_DataTransferFunction(List<I04_ATH> i04_ATH_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
            //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I05_KODAS_CH");
                dt.Columns.Add("I05_EIL_NR");
                dt.Columns.Add("I05_DOK_NR");
                dt.Columns.Add("I05_DATA_DOK");
                dt.Columns.Add("I05_DATA_MOK");
                dt.Columns.Add("I05_DATA_DSK");
                dt.Columns.Add("I05_APR");
                dt.Columns.Add("I05_SUMA");
                dt.Columns.Add("I05_SUMA_DSK");
                dt.Columns.Add("I05_SUMA_PLK");
                dt.Columns.Add("I05_KODAS_SS");
                dt.Columns.Add("I05_KODAS_VL");
                dt.Columns.Add("I05_KODAS_VL_S");
                dt.Columns.Add("I05_SUMA_VAL_DSK");
                dt.Columns.Add("I05_KOEF");
                dt.Columns.Add("I05_KOEF_S");
                dt.Columns.Add("I05_SUMA_VAL");
                dt.Columns.Add("I05_SUMA_VAL_S");
                dt.Columns.Add("I05_KODAS_IS");
                dt.Columns.Add("I05_KODAS_OS");
                dt.Columns.Add("I05_KODAS_OS_C");
                dt.Columns.Add("I05_KODAS_MS");
                dt.Columns.Add("I05_USERIS");
                dt.Columns.Add("I05_R_DATE");
                dt.Columns.Add("I05_ADDUSR");
                dt.Columns.Add("I05_KODAS_KT");
                dt.Columns.Add("I05_KODAS_K0");
                dt.Columns.Add("I05_SUMA_PER");

                foreach (var i  in i04_ATH_Temp)
                {
                    if (i.I05 != null)
                        foreach (var item in i.I05)
                        {
                            var row = dt.NewRow();

                            row["I05_KODAS_CH"] = item.I05_KODAS_CH;
                            row["I05_EIL_NR"] = item.I05_EIL_NR;
                            row["I05_DOK_NR"] = item.I05_DOK_NR;
                            row["I05_DATA_DOK"] = item.I05_DATA_DOK;
                            row["I05_DATA_MOK"] = item.I05_DATA_MOK;
                            row["I05_DATA_DSK"] = item.I05_DATA_DSK;
                            row["I05_APR"] = item.I05_APR;
                            row["I05_SUMA"] = item.I05_SUMA;
                            row["I05_SUMA_DSK"] = item.I05_SUMA_DSK;
                            row["I05_SUMA_PLK"] = item.I05_SUMA_PLK;
                            row["I05_KODAS_SS"] = item.I05_KODAS_SS;
                            row["I05_KODAS_VL"] = item.I05_KODAS_VL;
                            row["I05_KODAS_VL_S"] = item.I05_KODAS_VL_S;
                            row["I05_SUMA_VAL_DSK"] = item.I05_SUMA_VAL_DSK;
                            row["I05_KOEF"] = item.I05_KOEF;
                            row["I05_KOEF_S"] = item.I05_KOEF_S;
                            row["I05_SUMA_VAL"] = item.I05_SUMA_VAL;
                            row["I05_SUMA_VAL_S"] = item.I05_SUMA_VAL_S;
                            row["I05_KODAS_IS"] = item.I05_KODAS_IS;
                            row["I05_KODAS_OS"] = item.I05_KODAS_OS;
                            row["I05_KODAS_OS_C"] = item.I05_KODAS_OS_C;
                            row["I05_KODAS_MS"] = item.I05_KODAS_MS;
                            row["I05_USERIS"] = item.I05_USERIS;
                            row["I05_R_DATE"] = item.I05_R_DATE;
                            row["I05_ADDUSR"] = item.I05_ADDUSR;
                            row["I05_KODAS_KT"] = item.I05_KODAS_KT;
                            row["I05_KODAS_K0"] = item.I05_KODAS_K0;
                            row["I05_SUMA_PER"] = item.I05_SUMA_PER;

                            dt.Rows.Add(row);
                        }
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncklp].[I05_ATD]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }

        private static void VLN_I05_ATD_DataTransferFunction(List<I04_ATH> i04_ATH_Temp, string clinicusDBConnectionString)
        {
            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
            //clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG.txt";
            //FileInfo fi = new FileInfo(fileName);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("I05_KODAS_CH");
                dt.Columns.Add("I05_EIL_NR");
                dt.Columns.Add("I05_DOK_NR");
                dt.Columns.Add("I05_DATA_DOK");
                dt.Columns.Add("I05_DATA_MOK");
                dt.Columns.Add("I05_DATA_DSK");
                dt.Columns.Add("I05_APR");
                dt.Columns.Add("I05_SUMA");
                dt.Columns.Add("I05_SUMA_DSK");
                dt.Columns.Add("I05_SUMA_PLK");
                dt.Columns.Add("I05_KODAS_SS");
                dt.Columns.Add("I05_KODAS_VL");
                dt.Columns.Add("I05_KODAS_VL_S");
                dt.Columns.Add("I05_SUMA_VAL_DSK");
                dt.Columns.Add("I05_KOEF");
                dt.Columns.Add("I05_KOEF_S");
                dt.Columns.Add("I05_SUMA_VAL");
                dt.Columns.Add("I05_SUMA_VAL_S");
                dt.Columns.Add("I05_KODAS_IS");
                dt.Columns.Add("I05_KODAS_OS");
                dt.Columns.Add("I05_KODAS_OS_C");
                dt.Columns.Add("I05_KODAS_MS");
                dt.Columns.Add("I05_USERIS");
                dt.Columns.Add("I05_R_DATE");
                dt.Columns.Add("I05_ADDUSR");
                dt.Columns.Add("I05_KODAS_KT");
                dt.Columns.Add("I05_KODAS_K0");
                dt.Columns.Add("I05_SUMA_PER");

                foreach (var i in i04_ATH_Temp)
                {
                    if(i.I05 !=null)
                    foreach (var item in i.I05)
                    {
                        var row = dt.NewRow();

                        row["I05_KODAS_CH"] = item.I05_KODAS_CH;
                        row["I05_EIL_NR"] = item.I05_EIL_NR;
                        row["I05_DOK_NR"] = item.I05_DOK_NR;
                        row["I05_DATA_DOK"] = item.I05_DATA_DOK;
                        row["I05_DATA_MOK"] = item.I05_DATA_MOK;
                        row["I05_DATA_DSK"] = item.I05_DATA_DSK;
                        row["I05_APR"] = item.I05_APR;
                        row["I05_SUMA"] = item.I05_SUMA;
                        row["I05_SUMA_DSK"] = item.I05_SUMA_DSK;
                        row["I05_SUMA_PLK"] = item.I05_SUMA_PLK;
                        row["I05_KODAS_SS"] = item.I05_KODAS_SS;
                        row["I05_KODAS_VL"] = item.I05_KODAS_VL;
                        row["I05_KODAS_VL_S"] = item.I05_KODAS_VL_S;
                        row["I05_SUMA_VAL_DSK"] = item.I05_SUMA_VAL_DSK;
                        row["I05_KOEF"] = item.I05_KOEF;
                        row["I05_KOEF_S"] = item.I05_KOEF_S;
                        row["I05_SUMA_VAL"] = item.I05_SUMA_VAL;
                        row["I05_SUMA_VAL_S"] = item.I05_SUMA_VAL_S;
                        row["I05_KODAS_IS"] = item.I05_KODAS_IS;
                        row["I05_KODAS_OS"] = item.I05_KODAS_OS;
                        row["I05_KODAS_OS_C"] = item.I05_KODAS_OS_C;
                        row["I05_KODAS_MS"] = item.I05_KODAS_MS;
                        row["I05_USERIS"] = item.I05_USERIS;
                        row["I05_R_DATE"] = item.I05_R_DATE;
                        row["I05_ADDUSR"] = item.I05_ADDUSR;
                        row["I05_KODAS_KT"] = item.I05_KODAS_KT;
                        row["I05_KODAS_K0"] = item.I05_KODAS_K0;
                        row["I05_SUMA_PER"] = item.I05_SUMA_PER;

                        dt.Rows.Add(row);
                    }
                }

                using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
                {
                    try
                    {
                        destinationCon.Open();
                        if (destinationCon.State == ConnectionState.Open)
                        {

                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        //if (fi.Exists)
                        //{
                        //    fi.Delete();
                        //}

                        //using (StreamWriter sw = fi.CreateText())
                        //{
                        //    sw.WriteLine(ex.Message);
                        //}
                    }
                    using (SqlBulkCopy bc = new SqlBulkCopy(destinationCon))
                    {
                        try
                        {
                            bc.DestinationTableName = "[dbo].[syncvln].[I05_ATD]";
                            bc.WriteToServer(dt);
                        }
                        catch (Exception ex)
                        {
                            //if (fi.Exists)
                            //{
                            //    fi.Delete();
                            //}

                            //using (StreamWriter sw = fi.CreateText())
                            //{
                            //    sw.WriteLine(ex.Message);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //if (fi.Exists)
                //{
                //    fi.Delete();
                //}

                //using (StreamWriter sw = fi.CreateText())
                //{
                //    sw.WriteLine(ex.Message);
                //}
            }
        }


        private static IConfiguration _iconfiguration;

        static void Main(string[] args)
        {
            Console.WriteLine("Data transfer and dumping is going on.....");           

            var builder = new ConfigurationBuilder()
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            _iconfiguration = builder.Build();

            var clinicusDBConnectionString = _iconfiguration.GetConnectionString("Default");

            //string clinicusDBConnectionString = "Data Source=192.168.92.14;Initial Catalog=dbo;User Id=sync_c;Password=bNGh745ikm!a;";
            //string clinicusDBConnectionString = "Data Source=10.18.0.2;Initial Catalog=dbo;User Id=sync;Password=bNGh745ikm!a;";

            //string fileName = @"C:\Logs\RIVILE_TO_CLINICUS_DATA_DUMP_ERROR_LOG";
            //FileInfo fi = new FileInfo(fileName);          

            using (SqlConnection destinationCon = new SqlConnection(clinicusDBConnectionString))
            {
                try
                {
                    destinationCon.Open();
                    if (destinationCon.State == ConnectionState.Open)
                    {
                        SqlCommand cmd_KLP_I44_SKOL = new SqlCommand();
                        cmd_KLP_I44_SKOL.CommandTimeout = 0;
                        cmd_KLP_I44_SKOL.CommandText = "Delete FROM [dbo].[syncklp].[I44_SKOL]";
                        SqlCommand delCmd_KLP_I44_SKOL = new SqlCommand(cmd_KLP_I44_SKOL.CommandText, destinationCon);
                        delCmd_KLP_I44_SKOL.ExecuteNonQuery();

                        SqlCommand cmd_VLN_I44_SKOL = new SqlCommand();
                        cmd_VLN_I44_SKOL.CommandTimeout = 0;
                        cmd_VLN_I44_SKOL.CommandText = "Delete FROM [dbo].[syncvln].[I44_SKOL]";
                        SqlCommand delCmd_VLN_I44_SKOL = new SqlCommand(cmd_VLN_I44_SKOL.CommandText, destinationCon);
                        delCmd_VLN_I44_SKOL.ExecuteNonQuery();

                        //--------------------------------------------------------------------------------------------

                        SqlCommand cmd_KLP_N08_KLIJ = new SqlCommand();
                        cmd_KLP_N08_KLIJ.CommandTimeout = 0;
                        cmd_KLP_N08_KLIJ.CommandText = "Delete FROM [dbo].[syncklp].[N08_KLIJ]";
                        SqlCommand delCmd_KLP_N08_KLIJ = new SqlCommand(cmd_KLP_N08_KLIJ.CommandText, destinationCon);
                        delCmd_KLP_N08_KLIJ.ExecuteNonQuery();

                        SqlCommand cmd_VLN_N08_KLIJ = new SqlCommand();
                        cmd_VLN_N08_KLIJ.CommandTimeout = 0;
                        cmd_VLN_N08_KLIJ.CommandText = "Delete FROM [dbo].[syncvln].[N08_KLIJ]";
                        SqlCommand delCmd_VLN_N08_KLIJ = new SqlCommand(cmd_VLN_N08_KLIJ.CommandText, destinationCon);
                        delCmd_VLN_N08_KLIJ.ExecuteNonQuery();

                        //--------------------------------------------------------------------------------------------

                        SqlCommand cmd_KLP_N07_IMON = new SqlCommand();
                        cmd_KLP_N07_IMON.CommandTimeout = 0;
                        cmd_KLP_N07_IMON.CommandText = "Delete FROM [dbo].[syncklp].[N07_IMON]";
                        SqlCommand delCmd_KLP_N07_IMON = new SqlCommand(cmd_KLP_N07_IMON.CommandText, destinationCon);
                        delCmd_KLP_N07_IMON.ExecuteNonQuery();

                        SqlCommand cmd_VLN_N07_IMON = new SqlCommand();
                        cmd_VLN_N07_IMON.CommandTimeout = 0;
                        cmd_VLN_N07_IMON.CommandText = "Delete FROM [dbo].[syncvln].[N07_IMON]";
                        SqlCommand delCmd_VLN_N07_IMON = new SqlCommand(cmd_VLN_N07_IMON.CommandText, destinationCon);
                        delCmd_VLN_N07_IMON.ExecuteNonQuery();

                        //--------------------------------------------------------------------------------------------

                        SqlCommand cmd_KLP_T02_DKS = new SqlCommand();
                        cmd_KLP_T02_DKS.CommandTimeout = 0;
                        cmd_KLP_T02_DKS.CommandText = "Delete FROM [dbo].[syncklp].[T02_DKS]";
                        SqlCommand delCmd_KLP_T02_DKS = new SqlCommand(cmd_KLP_T02_DKS.CommandText, destinationCon);
                        delCmd_KLP_T02_DKS.ExecuteNonQuery();

                        SqlCommand cmd_VLN_T02_DKS = new SqlCommand();
                        cmd_VLN_T02_DKS.CommandTimeout = 0;
                        cmd_VLN_T02_DKS.CommandText = "Delete FROM [dbo].[syncvln].[T02_DKS]";
                        SqlCommand delCmd_VLN_T02_DKS = new SqlCommand(cmd_VLN_T02_DKS.CommandText, destinationCon);
                        delCmd_VLN_T02_DKS.ExecuteNonQuery();

                        //--------------------------------------------------------------------------------------------

                        SqlCommand cmd_KLP_I03_DKD = new SqlCommand();
                        cmd_KLP_I03_DKD.CommandTimeout = 0;
                        cmd_KLP_I03_DKD.CommandText = "Delete FROM [dbo].[syncklp].[I03_DKD]";
                        SqlCommand delCmd_KLP_I03_DKD = new SqlCommand(cmd_KLP_I03_DKD.CommandText, destinationCon);
                        delCmd_KLP_I03_DKD.ExecuteNonQuery();

                        SqlCommand cmd_VLN_I03_DKD = new SqlCommand();
                        cmd_VLN_I03_DKD.CommandTimeout = 0;
                        cmd_VLN_I03_DKD.CommandText = "Delete FROM [dbo].[syncvln].[I03_DKD]";
                        SqlCommand delCmd_VLN_I03_DKD = new SqlCommand(cmd_VLN_I03_DKD.CommandText, destinationCon);
                        delCmd_VLN_I03_DKD.ExecuteNonQuery();

                        //--------------------------------------------------------------------------------------------

                        SqlCommand cmd_KLP_I02_DKH = new SqlCommand();
                        cmd_KLP_I02_DKH.CommandTimeout = 0;
                        cmd_KLP_I02_DKH.CommandText = "Delete FROM [dbo].[syncklp].[I02_DKH]";
                        SqlCommand delCmd_KLP_I02_DKH = new SqlCommand(cmd_KLP_I02_DKH.CommandText, destinationCon);
                        delCmd_KLP_I02_DKH.ExecuteNonQuery();

                        SqlCommand cmd_VLN_I02_DKH = new SqlCommand();
                        cmd_VLN_I02_DKH.CommandTimeout = 0;
                        cmd_VLN_I02_DKH.CommandText = "Delete FROM [dbo].[syncvln].[I02_DKH]";
                        SqlCommand delCmd_VLN_I02_DKH = new SqlCommand(cmd_VLN_I02_DKH.CommandText, destinationCon);
                        delCmd_VLN_I02_DKH.ExecuteNonQuery();

                        //--------------------------------------------------------------------------------------------

                        SqlCommand cmd_KLP_I06_PARH = new SqlCommand();
                        cmd_KLP_I06_PARH.CommandTimeout = 0;
                        cmd_KLP_I06_PARH.CommandText = "Delete FROM [dbo].[syncklp].[I06_PARH]";
                        SqlCommand delCmd_KLP_I06_PARH = new SqlCommand(cmd_KLP_I06_PARH.CommandText, destinationCon);
                        delCmd_KLP_I06_PARH.ExecuteNonQuery();

                        SqlCommand cmd_VLN_I06_PARH = new SqlCommand();
                        cmd_VLN_I06_PARH.CommandTimeout = 0;
                        cmd_VLN_I06_PARH.CommandText = "Delete FROM [dbo].[syncvln].[I06_PARH]";
                        SqlCommand delCmd_VLN_I06_PARH = new SqlCommand(cmd_VLN_I06_PARH.CommandText, destinationCon);
                        delCmd_VLN_I06_PARH.ExecuteNonQuery();

                        //--------------------------------------------------------------------------------------------

                        SqlCommand cmd_KLP_I07_PARD = new SqlCommand();
                        cmd_KLP_I07_PARD.CommandTimeout = 0;
                        cmd_KLP_I07_PARD.CommandText = "Delete FROM [dbo].[syncklp].[I07_PARD]";
                        SqlCommand delCmd_KLP_I07_PARD = new SqlCommand(cmd_KLP_I07_PARD.CommandText, destinationCon);
                        delCmd_KLP_I07_PARD.ExecuteNonQuery();

                        SqlCommand cmd_VLN_I07_PARD = new SqlCommand();
                        cmd_VLN_I07_PARD.CommandTimeout = 0;
                        cmd_VLN_I07_PARD.CommandText = "Delete FROM [dbo].[syncvln].[I07_PARD]";
                        SqlCommand delCmd_VLN_I07_PARD = new SqlCommand(cmd_VLN_I07_PARD.CommandText, destinationCon);
                        delCmd_VLN_I07_PARD.ExecuteNonQuery();

                        //--------------------------------------------------------------------------------------------

                        SqlCommand cmd_KLP_A20_PA = new SqlCommand();
                        cmd_KLP_A20_PA.CommandTimeout = 0;
                        cmd_KLP_A20_PA.CommandText = "Delete FROM [dbo].[syncklp].[A20_PA]";
                        SqlCommand delCmd_KLP_A20_PA = new SqlCommand(cmd_KLP_A20_PA.CommandText, destinationCon);
                        delCmd_KLP_A20_PA.ExecuteNonQuery();

                        SqlCommand cmd_VLN_A20_PA = new SqlCommand();
                        cmd_VLN_A20_PA.CommandTimeout = 0;
                        cmd_VLN_A20_PA.CommandText = "Delete FROM [dbo].[syncvln].[A20_PA]";
                        SqlCommand delCmd_VLN_A20_PA = new SqlCommand(cmd_VLN_A20_PA.CommandText, destinationCon);
                        delCmd_VLN_A20_PA.ExecuteNonQuery();

                        //--------------------------------------------------------------------------------------------

                        SqlCommand cmd_KLP_A06_TAB = new SqlCommand();
                        cmd_KLP_A06_TAB.CommandTimeout = 0;
                        cmd_KLP_A06_TAB.CommandText = "Delete FROM [dbo].[syncklp].[A06_TAB]";
                        SqlCommand delCmd_KLP_A06_TAB = new SqlCommand(cmd_KLP_A06_TAB.CommandText, destinationCon);
                        delCmd_KLP_A06_TAB.ExecuteNonQuery();

                        SqlCommand cmd_VLN_A06_TAB = new SqlCommand();
                        cmd_VLN_A06_TAB.CommandTimeout = 0;
                        cmd_VLN_A06_TAB.CommandText = "Delete FROM [dbo].[syncvln].[A06_TAB]";
                        SqlCommand delCmd_VLN_A06_TAB = new SqlCommand(cmd_VLN_A06_TAB.CommandText, destinationCon);
                        delCmd_VLN_A06_TAB.ExecuteNonQuery();

                        //--------------------------------------------------------------------------------------------

                        SqlCommand cmd_KLP_N01_ACCT = new SqlCommand();
                        cmd_KLP_N01_ACCT.CommandTimeout = 0;
                        cmd_KLP_N01_ACCT.CommandText = "Delete FROM [dbo].[syncklp].[N01_ACCT]";
                        SqlCommand delCmd_KLP_N01_ACCT = new SqlCommand(cmd_KLP_N01_ACCT.CommandText, destinationCon);
                        delCmd_KLP_N01_ACCT.ExecuteNonQuery();

                        SqlCommand cmd_VLN_N01_ACCT = new SqlCommand();
                        cmd_VLN_N01_ACCT.CommandTimeout = 0;
                        cmd_VLN_N01_ACCT.CommandText = "Delete FROM [dbo].[syncvln].[N01_ACCT]";
                        SqlCommand delCmd_VLN_N01_ACCT = new SqlCommand(cmd_VLN_N01_ACCT.CommandText, destinationCon);
                        delCmd_VLN_N01_ACCT.ExecuteNonQuery();

                        //--------------------------------------------------------------------------------------------

                        SqlCommand cmd_KLP_I17_VPRO = new SqlCommand();
                        cmd_KLP_I17_VPRO.CommandTimeout = 0;
                        cmd_KLP_I17_VPRO.CommandText = "Delete FROM [dbo].[syncklp].[I17_VPRO]";
                        SqlCommand delCmd_KLP_I17_VPRO = new SqlCommand(cmd_KLP_I17_VPRO.CommandText, destinationCon);
                        delCmd_KLP_I17_VPRO.ExecuteNonQuery();

                        SqlCommand cmd_VLN_I17_VPRO = new SqlCommand();
                        cmd_VLN_I17_VPRO.CommandTimeout = 0;
                        cmd_VLN_I17_VPRO.CommandText = "Delete FROM [dbo].[syncvln].[I17_VPRO]";
                        SqlCommand delCmd_VLN_I17_VPRO = new SqlCommand(cmd_VLN_I17_VPRO.CommandText, destinationCon);
                        delCmd_VLN_I17_VPRO.ExecuteNonQuery();

                        //--------------------------------------------------------------------------------------------

                        SqlCommand cmd_KLP_N17_PROD = new SqlCommand();
                        cmd_KLP_N17_PROD.CommandTimeout = 0;
                        cmd_KLP_N17_PROD.CommandText = "Delete FROM [dbo].[syncklp].[N17_PROD]";
                        SqlCommand delCmd_KLP_N17_PROD = new SqlCommand(cmd_KLP_N17_PROD.CommandText, destinationCon);
                        delCmd_KLP_N17_PROD.ExecuteNonQuery();

                        SqlCommand cmd_VLN_N17_PROD = new SqlCommand();
                        cmd_VLN_N17_PROD.CommandTimeout = 0;
                        cmd_VLN_N17_PROD.CommandText = "Delete FROM [dbo].[syncvln].[N17_PROD]";
                        SqlCommand delCmd_VLN_N17_PROD = new SqlCommand(cmd_VLN_N17_PROD.CommandText, destinationCon);
                        delCmd_VLN_N17_PROD.ExecuteNonQuery();

                        //--------------------------------------------------------------------------------------------

                        SqlCommand cmd_KLP_T03_SDOK = new SqlCommand();
                        cmd_KLP_T03_SDOK.CommandTimeout = 0;
                        cmd_KLP_T03_SDOK.CommandText = "Delete FROM [dbo].[syncklp].[T03_SDOK]";
                        SqlCommand delCmd_KLP_T03_SDOK = new SqlCommand(cmd_KLP_T03_SDOK.CommandText, destinationCon);
                        delCmd_KLP_T03_SDOK.ExecuteNonQuery();

                        SqlCommand cmd_VLN_T03_SDOK = new SqlCommand();
                        cmd_VLN_T03_SDOK.CommandTimeout = 0;
                        cmd_VLN_T03_SDOK.CommandText = "Delete FROM [dbo].[syncvln].[T03_SDOK]";
                        SqlCommand delCmd_VLN_T03_SDOK = new SqlCommand(cmd_VLN_T03_SDOK.CommandText, destinationCon);
                        delCmd_VLN_T03_SDOK.ExecuteNonQuery();

                        //--------------------------------------------------------------------------------------------

                        SqlCommand cmd_KLP_I04_ATH = new SqlCommand();
                        cmd_KLP_I04_ATH.CommandTimeout = 0;
                        cmd_KLP_I04_ATH.CommandText = "Delete FROM [dbo].[syncklp].[I04_ATH]";
                        SqlCommand delCmd_KLP_I04_ATH = new SqlCommand(cmd_KLP_I04_ATH.CommandText, destinationCon);
                        delCmd_KLP_I04_ATH.ExecuteNonQuery();

                        SqlCommand cmd_VLN_I04_ATH = new SqlCommand();
                        cmd_VLN_I04_ATH.CommandTimeout = 0;
                        cmd_VLN_I04_ATH.CommandText = "Delete FROM [dbo].[syncvln].[I04_ATH]";
                        SqlCommand delCmd_VLN_I04_ATH = new SqlCommand(cmd_VLN_I04_ATH.CommandText, destinationCon);
                        delCmd_KLP_I04_ATH.ExecuteNonQuery();

                        //--------------------------------------------------------------------------------------------

                        SqlCommand cmd_KLP_I05_ATD = new SqlCommand();
                        cmd_KLP_I05_ATD.CommandTimeout = 0;
                        cmd_KLP_I05_ATD.CommandText = "Delete FROM [dbo].[syncklp].[I05_ATD]";
                        SqlCommand delCmd_KLP_I05_ATD = new SqlCommand(cmd_KLP_I05_ATD.CommandText, destinationCon);
                        delCmd_KLP_I05_ATD.ExecuteNonQuery();

                        SqlCommand cmd_VLN_I05_ATD = new SqlCommand();
                        cmd_VLN_I05_ATD.CommandTimeout = 0;
                        cmd_VLN_I05_ATD.CommandText = "Delete FROM [dbo].[syncvln].[I05_ATD]";
                        SqlCommand delCmd_VLN_I05_ATD = new SqlCommand(cmd_VLN_I05_ATD.CommandText, destinationCon);
                        delCmd_VLN_I05_ATD.ExecuteNonQuery();
                    }
                    else
                    {

                    }
                }
                catch (Exception ex)
                {
                    //if (fi.Exists)
                    //{
                    //    fi.Delete();
                    //}

                    //using (StreamWriter sw = fi.CreateText())
                    //{
                    //    sw.WriteLine(ex.Message);
                    //}
                }
            }

            KLP_I44_SKOL_RunAsync(clinicusDBConnectionString).Wait();
            VLN_I44_SKOL_RunAsync(clinicusDBConnectionString).Wait();

            KLP_N08_KLIJ_RunAsync(clinicusDBConnectionString).Wait();
            VLN_N08_KLIJ_RunAsync(clinicusDBConnectionString).Wait();

            KLP_N07_IMON_RunAsync(clinicusDBConnectionString).Wait();
            VLN_N07_IMON_RunAsync(clinicusDBConnectionString).Wait();

            KLP_T02_DKS_RunAsync(clinicusDBConnectionString).Wait();
            VLN_T02_DKS_RunAsync(clinicusDBConnectionString).Wait();

            KLP_I03_DKD_RunAsync(clinicusDBConnectionString).Wait();
            VLN_I03_DKD_RunAsync(clinicusDBConnectionString).Wait();

            KLP_I02_DKH_RunAsync(clinicusDBConnectionString).Wait();
            VLN_I02_DKH_RunAsync(clinicusDBConnectionString).Wait();

            KLP_I06_PARH_RunAsync(clinicusDBConnectionString).Wait();
            VLN_I06_PARH_RunAsync(clinicusDBConnectionString).Wait();

            KLP_I07_PARD_RunAsync(clinicusDBConnectionString).Wait();
            VLN_I07_PARD_RunAsync(clinicusDBConnectionString).Wait();

            KLP_A20_PA_RunAsync(clinicusDBConnectionString).Wait();
            VLN_A20_PA_RunAsync(clinicusDBConnectionString).Wait();

            KLP_A06_TAB_RunAsync(clinicusDBConnectionString).Wait();
            VLN_A06_TAB_RunAsync(clinicusDBConnectionString).Wait();

            KLP_N01_ACCT_RunAsync(clinicusDBConnectionString).Wait();
            VLN_N01_ACCT_RunAsync(clinicusDBConnectionString).Wait();

            KLP_I17_VPRO_RunAsync(clinicusDBConnectionString).Wait();
            VLN_I17_VPRO_RunAsync(clinicusDBConnectionString).Wait();

            KLP_N17_PROD_RunAsync(clinicusDBConnectionString).Wait();
            VLN_N17_PROD_RunAsync(clinicusDBConnectionString).Wait();

            KLP_T03_SDOK_RunAsync(clinicusDBConnectionString).Wait();
            VLN_T03_SDOK_RunAsync(clinicusDBConnectionString).Wait();

            KLP_I04_ATH_RunAsync(clinicusDBConnectionString).Wait();
            VLN_I04_ATH_RunAsync(clinicusDBConnectionString).Wait();

            KLP_I05_ATD_RunAsync(clinicusDBConnectionString).Wait();
            VLN_I05_ATD_RunAsync(clinicusDBConnectionString).Wait();

            Console.WriteLine();
            Console.WriteLine("Data transfer and dumping is completed.");            
        }

        static async Task KLP_I44_SKOL_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                I44_SKOL_Collection i44_SKOL = new I44_SKOL_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_I44_LIST\",\"params\": {\"list\": \"A\",\"fil\": \"I44_KODAS_SS = '2410'\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        i44_SKOL = JsonConvert.DeserializeObject<I44_SKOL_Collection>(jsonString, settings);

                        if (i44_SKOL.I44 != null)
                        {
                            if (i44_SKOL.I44.Count > 0)
                            {
                                var i44_SKOL_Data = i44_SKOL.I44;
                                KLP_I44_SKOL_DataTransferFunction(i44_SKOL_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i44_SKOL.I44.Count);
            }
        }

        static async Task VLN_I44_SKOL_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                I44_SKOL_Collection i44_SKOL = new I44_SKOL_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_I44_LIST\",\"params\": {\"list\": \"A\",\"fil\": \"I44_KODAS_SS = '2410'\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        i44_SKOL = JsonConvert.DeserializeObject<I44_SKOL_Collection>(jsonString, settings);

                        if (i44_SKOL.I44 != null)
                        {
                            if (i44_SKOL.I44.Count > 0)
                            {
                                var i44_SKOL_Data = i44_SKOL.I44;
                                VLN_I44_SKOL_DataTransferFunction(i44_SKOL_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i44_SKOL.I44.Count);
            }
        }


        static async Task KLP_N08_KLIJ_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                N08_KLIJ_Collection n08_KLIJ = new N08_KLIJ_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_N08_LIST\",\"params\": {\"list\": \"A\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        n08_KLIJ = JsonConvert.DeserializeObject<N08_KLIJ_Collection>(jsonString, settings);

                        if (n08_KLIJ.N08 != null)
                        {
                            if (n08_KLIJ.N08.Count > 0)
                            {
                                var n08_KLIJ_Data = n08_KLIJ.N08;
                                KLP_N08_KLIJ_DataTransferFunction(n08_KLIJ_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < n08_KLIJ.N08.Count);
            }
        }

        static async Task VLN_N08_KLIJ_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                N08_KLIJ_Collection n08_KLIJ = new N08_KLIJ_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_N08_LIST\",\"params\": {\"list\": \"A\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        n08_KLIJ = JsonConvert.DeserializeObject<N08_KLIJ_Collection>(jsonString, settings);

                        if (n08_KLIJ.N08 != null)
                        {
                            if (n08_KLIJ.N08.Count > 0)
                            {
                                var n08_KLIJ_Data = n08_KLIJ.N08;
                                VLN_N08_KLIJ_DataTransferFunction(n08_KLIJ_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < n08_KLIJ.N08.Count);
            }
        }


        static async Task KLP_N07_IMON_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                N07_IMON_Collection n07_IMON = new N07_IMON_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_N07_LIST\",\"params\": {\"list\": \"A\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        n07_IMON = JsonConvert.DeserializeObject<N07_IMON_Collection>(jsonString, settings);

                        if (n07_IMON.N07 != null)
                        {
                            if (n07_IMON.N07.Count > 0)
                            {
                                var n07_IMON_Data = n07_IMON.N07;
                                KLP_N07_IMON_DataTransferFunction(n07_IMON_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < n07_IMON.N07.Count);
            }
        }

        static async Task VLN_N07_IMON_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                N07_IMON_Collection n07_IMON = new N07_IMON_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_N07_LIST\",\"params\": {\"list\": \"A\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        n07_IMON = JsonConvert.DeserializeObject<N07_IMON_Collection>(jsonString, settings);

                        if (n07_IMON.N07 != null)
                        {
                            if (n07_IMON.N07.Count > 0)
                            {
                                var n07_IMON_Data = n07_IMON.N07;
                                VLN_N07_IMON_DataTransferFunction(n07_IMON_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < n07_IMON.N07.Count);
            }
        }


        static async Task KLP_T02_DKS_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                T02_DKS_Collection t02_DKS = new T02_DKS_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_VIEWS_LIST\",\"params\": {\"view_name\": \"v_RGI_T02\",\"pagenumber\": " + i++ + ",\"order_by\": \"T02_R_DATE DESC\"}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        t02_DKS = JsonConvert.DeserializeObject<T02_DKS_Collection>(jsonString, settings);

                        if (t02_DKS.v_RGI_T02 != null)
                        {
                            if (t02_DKS.v_RGI_T02.Count > 0)
                            {
                                var t02_DKS_Data = t02_DKS.v_RGI_T02;
                                KLP_T02_DKS_DataTransferFunction(t02_DKS_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < t02_DKS.v_RGI_T02.Count);
            }
        }

        static async Task VLN_T02_DKS_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                T02_DKS_Collection t02_DKS = new T02_DKS_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_VIEWS_LIST\",\"params\": {\"view_name\": \"v_RGI_T02\",\"pagenumber\": " + i++ + ",\"order_by\": \"T02_R_DATE DESC\"}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        t02_DKS = JsonConvert.DeserializeObject<T02_DKS_Collection>(jsonString, settings);

                        if (t02_DKS.v_RGI_T02 != null)
                        {
                            if (t02_DKS.v_RGI_T02.Count > 0)
                            {
                                var t02_DKS_Data = t02_DKS.v_RGI_T02;
                                VLN_T02_DKS_DataTransferFunction(t02_DKS_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < t02_DKS.v_RGI_T02.Count);
            }
        }


        static async Task KLP_I06_PARH_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                I06_PARH_Collection i06_PARH = new I06_PARH_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_I06_LIST\",\"params\": {\"list\": \"H\",\"fil\": \"YEAR(I06_OP_DATA) = YEAR(getdate())\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        i06_PARH = JsonConvert.DeserializeObject<I06_PARH_Collection>(jsonString, settings);

                        if (i06_PARH.I06 != null)
                        {
                            if (i06_PARH.I06.Count > 0)
                            {
                                var i06_PARH_Data = i06_PARH.I06;
                                KLP_I06_PARH_DataTransferFunction(i06_PARH_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i06_PARH.I06.Count);
            }
        }

        static async Task VLN_I06_PARH_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                I06_PARH_Collection i06_PARH = new I06_PARH_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_I06_LIST\",\"params\": {\"list\": \"H\",\"fil\": \"YEAR(I06_OP_DATA) = YEAR(getdate())\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        i06_PARH = JsonConvert.DeserializeObject<I06_PARH_Collection>(jsonString, settings);

                        if (i06_PARH.I06 != null)
                        {
                            if (i06_PARH.I06.Count > 0)
                            {
                                var i06_PARH_Data = i06_PARH.I06;
                                VLN_I06_PARH_DataTransferFunction(i06_PARH_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i06_PARH.I06.Count);
            }
        }


        static async Task KLP_I17_VPRO_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                I17_VPRO_Collection i17_VPRO = new I17_VPRO_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_I17_LIST\",\"params\": {\"list\": \"A\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        i17_VPRO = JsonConvert.DeserializeObject<I17_VPRO_Collection>(jsonString, settings);

                        if (i17_VPRO.I17 != null)
                        {
                            if (i17_VPRO.I17.Count > 0)
                            {
                                var i17_VPRO_Data = i17_VPRO.I17;
                                KLP_I17_VPRO_DataTransferFunction(i17_VPRO_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i17_VPRO.I17.Count);
            }
        }

        static async Task VLN_I17_VPRO_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                I17_VPRO_Collection i17_VPRO = new I17_VPRO_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_I17_LIST\",\"params\": {\"list\": \"A\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        i17_VPRO = JsonConvert.DeserializeObject<I17_VPRO_Collection>(jsonString, settings);

                        if (i17_VPRO.I17 != null)
                        {
                            if (i17_VPRO.I17.Count > 0)
                            {
                                var i17_VPRO_Data = i17_VPRO.I17;
                                VLN_I17_VPRO_DataTransferFunction(i17_VPRO_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i17_VPRO.I17.Count);
            }
        }


        static async Task KLP_T03_SDOK_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                T03_SDOK_Collection t03_SDOK = new T03_SDOK_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_T03_LIST\",\"params\": {\"list\": \"A\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        t03_SDOK = JsonConvert.DeserializeObject<T03_SDOK_Collection>(jsonString, settings);

                        if (t03_SDOK.T03 != null)
                        {
                            if (t03_SDOK.T03.Count > 0)
                            {
                                var t03_SDOK_Data = t03_SDOK.T03;
                                KLP_T03_SDOK_DataTransferFunction(t03_SDOK_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < t03_SDOK.T03.Count);
            }
        }

        static async Task VLN_T03_SDOK_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                T03_SDOK_Collection t03_SDOK = new T03_SDOK_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_T03_LIST\",\"params\": {\"list\": \"A\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        t03_SDOK = JsonConvert.DeserializeObject<T03_SDOK_Collection>(jsonString, settings);

                        if (t03_SDOK.T03 != null)
                        {
                            if (t03_SDOK.T03.Count > 0)
                            {
                                var t03_SDOK_Data = t03_SDOK.T03;
                                VLN_T03_SDOK_DataTransferFunction(t03_SDOK_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < t03_SDOK.T03.Count);
            }
        }


        static async Task KLP_N17_PROD_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                N17_PROD_Collection n17_PROD = new N17_PROD_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_N17_LIST\",\"params\": {\"list\": \"A\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        n17_PROD = JsonConvert.DeserializeObject<N17_PROD_Collection>(jsonString, settings);

                        if (n17_PROD.N17 != null)
                        {
                            if (n17_PROD.N17.Count > 0)
                            {
                                var n17_PROD_Data = n17_PROD.N17;
                                KLP_N17_PROD_DataTransferFunction(n17_PROD_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < n17_PROD.N17.Count);
            }
        }

        static async Task VLN_N17_PROD_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                N17_PROD_Collection n17_PROD = new N17_PROD_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_N17_LIST\",\"params\": {\"list\": \"A\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        n17_PROD = JsonConvert.DeserializeObject<N17_PROD_Collection>(jsonString, settings);

                        if (n17_PROD.N17 != null)
                        {
                            if (n17_PROD.N17.Count > 0)
                            {
                                var n17_PROD_Data = n17_PROD.N17;
                                VLN_N17_PROD_DataTransferFunction(n17_PROD_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < n17_PROD.N17.Count);
            }
        }


        static async Task KLP_I03_DKD_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                I03_DKD_Collection i03_DKD = new I03_DKD_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_VIEWS_LIST\",\"params\": {\"view_name\": \"v_RGI_I03\",\"fil\": \"I03_KODAS_ZS = 'SASK_UZDARYM'\",\"pagenumber\": " + i++ + ",\"order_by\": \"I03_R_DATE DESC\"}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        i03_DKD = JsonConvert.DeserializeObject<I03_DKD_Collection>(jsonString, settings);

                        if (i03_DKD.v_RGI_I03 != null)
                        {
                            if (i03_DKD.v_RGI_I03.Count > 0)
                            {
                                var i03_DKD_Data = i03_DKD.v_RGI_I03;
                                KLP_I03_DKD_DataTransferFunction(i03_DKD_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i03_DKD.v_RGI_I03.Count);
            }
        }

        static async Task VLN_I03_DKD_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                I03_DKD_Collection i03_DKD = new I03_DKD_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_VIEWS_LIST\",\"params\": {\"view_name\": \"v_RGI_I03\",\"fil\": \"I03_KODAS_ZS = 'SASK_UZDARYM'\",\"pagenumber\": " + i++ + ",\"order_by\": \"I03_R_DATE DESC\"}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        i03_DKD = JsonConvert.DeserializeObject<I03_DKD_Collection>(jsonString, settings);

                        if (i03_DKD.v_RGI_I03 != null)
                        {
                            if (i03_DKD.v_RGI_I03.Count > 0)
                            {
                                var i03_DKD_Data = i03_DKD.v_RGI_I03;
                                VLN_I03_DKD_DataTransferFunction(i03_DKD_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i03_DKD.v_RGI_I03.Count);
            }
        }


        static async Task KLP_I02_DKH_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                I02_DKH_Collection i02_DKH = new I02_DKH_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_VIEWS_LIST\",\"params\": {\"view_name\": \"v_RGI_I02\",\"fil\": \"I02_KODAS_ZS = 'SASK_UZDARYM'\",\"pagenumber\": " + i++ + ",\"order_by\": \"I02_KODAS_DH\"}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        i02_DKH = JsonConvert.DeserializeObject<I02_DKH_Collection>(jsonString, settings);

                        if (i02_DKH.v_RGI_I02 != null)
                        {
                            if (i02_DKH.v_RGI_I02.Count > 0)
                            {
                                var i02_DKH_Data = i02_DKH.v_RGI_I02;
                                KLP_I02_DKH_DataTransferFunction(i02_DKH_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i02_DKH.v_RGI_I02.Count);
            }
        }

        static async Task VLN_I02_DKH_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                I02_DKH_Collection i02_DKH = new I02_DKH_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_VIEWS_LIST\",\"params\": {\"view_name\": \"v_RGI_I02\",\"fil\": \"I02_KODAS_ZS = 'SASK_UZDARYM'\",\"pagenumber\": " + i++ + ",\"order_by\": \"I02_KODAS_DH\"}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        i02_DKH = JsonConvert.DeserializeObject<I02_DKH_Collection>(jsonString, settings);

                        if (i02_DKH.v_RGI_I02 != null)
                        {
                            if (i02_DKH.v_RGI_I02.Count > 0)
                            {
                                var i02_DKH_Data = i02_DKH.v_RGI_I02;
                                VLN_I02_DKH_DataTransferFunction(i02_DKH_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i02_DKH.v_RGI_I02.Count);
            }
        }


        static async Task KLP_I07_PARD_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                I06_PARH_Collection i06_PARH = new I06_PARH_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_I06_LIST\",\"params\": {\"list\": \"A\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        i06_PARH = JsonConvert.DeserializeObject<I06_PARH_Collection>(jsonString, settings);

                        if (i06_PARH.I06 != null)
                        {
                            if (i06_PARH.I06.Count > 0)
                            {
                                var i06_PARH_Data = i06_PARH.I06;
                                KLP_I07_PARD_DataTransferFunction(i06_PARH_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i06_PARH.I06.Count);
            }
        }

        static async Task VLN_I07_PARD_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                I06_PARH_Collection i06_PARH = new I06_PARH_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_I06_LIST\",\"params\": {\"list\": \"A\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        i06_PARH = JsonConvert.DeserializeObject<I06_PARH_Collection>(jsonString, settings);

                        if (i06_PARH.I06 != null)
                        {
                            if (i06_PARH.I06.Count > 0)
                            {
                                var i06_PARH_Data = i06_PARH.I06;
                                VLN_I07_PARD_DataTransferFunction(i06_PARH_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i06_PARH.I06.Count);
            }
        }


        static async Task KLP_A20_PA_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                A20_PA_Collection a20_PA = new A20_PA_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_VIEWS_LIST\",\"params\": {\"view_name\": \"v_RGI_A20\",\"pagenumber\": " + i++ + ",\"order_by\": \"A20_KODAS_LO\"}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        a20_PA = JsonConvert.DeserializeObject<A20_PA_Collection>(jsonString, settings);

                        if (a20_PA.v_RGI_A20 != null)
                        {
                            if (a20_PA.v_RGI_A20.Count > 0)
                            {
                                var a20_PA_Data = a20_PA.v_RGI_A20;
                                KLP_A20_PA_DataTransferFunction(a20_PA_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < a20_PA.v_RGI_A20.Count);
            }
        }

        static async Task VLN_A20_PA_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                A20_PA_Collection a20_PA = new A20_PA_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_VIEWS_LIST\",\"params\": {\"view_name\": \"v_RGI_A20\",\"pagenumber\": " + i++ + ",\"order_by\": \"A20_KODAS_LO\"}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        a20_PA = JsonConvert.DeserializeObject<A20_PA_Collection>(jsonString, settings);

                        if (a20_PA.v_RGI_A20 != null)
                        {
                            if (a20_PA.v_RGI_A20.Count > 0)
                            {
                                var a20_PA_Data = a20_PA.v_RGI_A20;
                                VLN_A20_PA_DataTransferFunction(a20_PA_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < a20_PA.v_RGI_A20.Count);
            }
        }


        static async Task KLP_A06_TAB_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                A06_TAB_Collection a06_TAB = new A06_TAB_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_VIEWS_LIST\",\"params\": {\"view_name\": \"v_RGI_A06\",\"pagenumber\": " + i++ + ",\"order_by\": \"A06_KODAS_TB\"}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        a06_TAB = JsonConvert.DeserializeObject<A06_TAB_Collection>(jsonString, settings);

                        if (a06_TAB.v_RGI_A06 != null)
                        {
                            if (a06_TAB.v_RGI_A06.Count > 0)
                            {
                                var a06_TAB_Data = a06_TAB.v_RGI_A06;
                                KLP_A06_TAB_DataTransferFunction(a06_TAB_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < a06_TAB.v_RGI_A06.Count);
            }
        }

        static async Task VLN_A06_TAB_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                A06_TAB_Collection a06_TAB = new A06_TAB_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_VIEWS_LIST\",\"params\": {\"view_name\": \"v_RGI_A06\",\"pagenumber\": " + i++ + ",\"order_by\": \"A06_KODAS_TB\"}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        a06_TAB = JsonConvert.DeserializeObject<A06_TAB_Collection>(jsonString, settings);

                        if (a06_TAB.v_RGI_A06 != null)
                        {
                            if (a06_TAB.v_RGI_A06.Count > 0)
                            {
                                var a06_TAB_Data = a06_TAB.v_RGI_A06;
                                VLN_A06_TAB_DataTransferFunction(a06_TAB_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < a06_TAB.v_RGI_A06.Count);
            }
        }


        static async Task KLP_N01_ACCT_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                N01_ACCT_Collection n01_ACCT = new N01_ACCT_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_VIEWS_LIST\",\"params\": {\"view_name\": \"v_RGI_N01\",\"pagenumber\": " + i++ + ",\"order_by\": \"N01_KODAS_SS\"}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        n01_ACCT = JsonConvert.DeserializeObject<N01_ACCT_Collection>(jsonString, settings);

                        if (n01_ACCT.v_RGI_N01 != null)
                        {
                            if (n01_ACCT.v_RGI_N01.Count > 0)
                            {
                                var n01_ACCT_Data = n01_ACCT.v_RGI_N01;
                                KLP_N01_ACCT_DataTransferFunction(n01_ACCT_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < n01_ACCT.v_RGI_N01.Count);
            }
        }

        static async Task VLN_N01_ACCT_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                N01_ACCT_Collection n01_ACCT = new N01_ACCT_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_VIEWS_LIST\",\"params\": {\"view_name\": \"v_RGI_N01\",\"pagenumber\": " + i++ + ",\"order_by\": \"N01_KODAS_SS\"}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        n01_ACCT = JsonConvert.DeserializeObject<N01_ACCT_Collection>(jsonString, settings);

                        if (n01_ACCT.v_RGI_N01 != null)
                        {
                            if (n01_ACCT.v_RGI_N01.Count > 0)
                            {
                                var n01_ACCT_Data = n01_ACCT.v_RGI_N01;
                                VLN_N01_ACCT_DataTransferFunction(n01_ACCT_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < n01_ACCT.v_RGI_N01.Count);
            }
        }


        static async Task KLP_I04_ATH_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                I04_ATH_Collection i04_ATH = new I04_ATH_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_I04_LIST\",\"params\": {\"list\": \"H\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        i04_ATH = JsonConvert.DeserializeObject<I04_ATH_Collection>(jsonString, settings);

                        if (i04_ATH.I04 != null)
                        {
                            if (i04_ATH.I04.Count > 0)
                            {
                                var i04_ATH_Data = i04_ATH.I04;
                                KLP_I04_ATH_DataTransferFunction(i04_ATH_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i04_ATH.I04.Count);
            }
        }

        static async Task VLN_I04_ATH_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                I04_ATH_Collection i04_ATH = new I04_ATH_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_I04_LIST\",\"params\": {\"list\": \"H\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        var settings = new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            MissingMemberHandling = MissingMemberHandling.Ignore
                        };

                        i04_ATH = JsonConvert.DeserializeObject<I04_ATH_Collection>(jsonString, settings);

                        if (i04_ATH.I04 != null)
                        {
                            if (i04_ATH.I04.Count > 0)
                            {
                                var i04_ATH_Data = i04_ATH.I04;
                                VLN_I04_ATH_DataTransferFunction(i04_ATH_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i04_ATH.I04.Count);
            }
        }


        static async Task KLP_I05_ATD_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "ZGOAFMS.fU7xZ3C4GXkuIIs5dWEwHryqT0QK8aujqUIAYLwv");

                I04_ATH_Collection i04_ATH = new I04_ATH_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_I04_LIST\",\"params\": {\"list\": \"A\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        //var settings = new JsonSerializerSettings
                        //{
                        //    NullValueHandling = NullValueHandling.Ignore,
                        //    MissingMemberHandling = MissingMemberHandling.Ignore
                        //};

                        i04_ATH = JsonConvert.DeserializeObject<I04_ATH_Collection>(jsonString,
                            new JsonSerializerSettings
                            {
                                Error = (sender, args) =>
                                {
                                    //Console.WriteLine(args.ErrorContext.Error.Message);
                                    args.ErrorContext.Handled = true;
                                }
                            });

                        if (i04_ATH.I04 != null)
                        {
                            if (i04_ATH.I04.Count > 0)
                            {
                                var i04_ATH_Data = i04_ATH.I04;
                                KLP_I05_ATD_DataTransferFunction(i04_ATH_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i04_ATH.I04.Count);
            }
        }

        static async Task VLN_I05_ATD_RunAsync(string clinicusDBConnectionString)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.manorivile.lt/client/v2");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("ApiKey", "1692OWZ.ZnYKrZtehfIEL5JsTywLhZRumgDH1rKRP6KZgHl3");

                I04_ATH_Collection i04_ATH = new I04_ATH_Collection();
                int i = 1;
                do
                {
                    string paramObj = "{\"method\": \"GET_I04_LIST\",\"params\": {\"list\": \"A\",\"pagenumber\": " + i++ + "}}";
                    var content = new StringContent(paramObj, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(client.BaseAddress, content);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();

                        //var settings = new JsonSerializerSettings
                        //{
                        //    NullValueHandling = NullValueHandling.Ignore,
                        //    MissingMemberHandling = MissingMemberHandling.Ignore
                        //};

                        i04_ATH = JsonConvert.DeserializeObject<I04_ATH_Collection>(jsonString,                             
                            new JsonSerializerSettings
                            {
                                Error = (sender, args) =>
                                {
                                    //Console.WriteLine(args.ErrorContext.Error.Message);
                                    args.ErrorContext.Handled = true;
                                }
                            });

                        if (i04_ATH.I04 != null)
                        {
                            if (i04_ATH.I04.Count > 0)
                            {
                                var i04_ATH_Data = i04_ATH.I04;
                                VLN_I05_ATD_DataTransferFunction(i04_ATH_Data, clinicusDBConnectionString);
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                } while (i < i04_ATH.I04.Count);
            }
        }
    }
}