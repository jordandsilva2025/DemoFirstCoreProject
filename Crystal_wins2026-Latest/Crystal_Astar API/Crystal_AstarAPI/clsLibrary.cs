using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Linq;
using System.Web;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Crystal_AstarAPI
{
    public class clsLibrary
    {
        [Obsolete]
        public static string get_first_value(string strSource, OracleConnection cnConnection)
        {
            OracleCommand cmdGet_Value = new OracleCommand();

            if (cnConnection.State == ConnectionState.Open)
                cnConnection.Close();

            cnConnection.Open();

            cmdGet_Value.Connection = cnConnection;
            cmdGet_Value.CommandType = CommandType.Text;
            cmdGet_Value.CommandText = strSource;

            string rVal = Convert.ToString(cmdGet_Value.ExecuteScalar());

            cnConnection.Close();

            return rVal;
        }

        [Obsolete]
        public static DataTable getDataTable(string strSource, OracleConnection cnConnection)
        {
            DataTable dtTable = new DataTable();

            if (cnConnection.State == ConnectionState.Open)
                cnConnection.Close();

            cnConnection.Open();

            OracleCommand cmdData = new OracleCommand()
            {
                Connection = cnConnection,
                CommandType = CommandType.Text,
                CommandText = strSource
            };

            OracleDataReader drData = cmdData.ExecuteReader();

            dtTable.Load(drData);

            cnConnection.Close();

            return dtTable;
        }

        [Obsolete]
        public static string UpdateData(string strSource, OracleConnection cnConnection)
        {
            try
            {
                if (cnConnection.State == ConnectionState.Open)
                    cnConnection.Close();

                cnConnection.Open();

                OracleCommand cmdData = new OracleCommand()
                {
                    Connection = cnConnection,
                    CommandType = CommandType.Text,
                    CommandText = strSource
                };

                cmdData.ExecuteNonQuery();

                cnConnection.Close();

                return "0";

            }
            catch (Exception e)
            {
                return e.Message;
            }

        }

        public static string Encrypt(string sText)
        {
            string EncryptRet = default;
            string sVar1 = "";
            string sVar2 = "";
            int i;
            var loopTo = Strings.Len(sText);
            for (i = 1; i <= loopTo; i++)
                sVar1 = sVar1 + (char)(Strings.Asc(Strings.Mid(sText, i, 1)) + 10);
            sVar1 = Strings.StrReverse(sVar1);
            var loopTo1 = Strings.Len(sVar1);
            for (i = 1; i <= loopTo1; i++)
                sVar2 = sVar2 + Strings.Asc(Strings.Mid(sVar1, i, 1)) + " ";
            EncryptRet = sVar2;
            return EncryptRet;
        }



        public static string Decrypt(string sText)
        {
            string DecryptRet = default;
            string sVar1 = "";
            string sVar2 = "";
            string sVar3 = "";
            int i;
            var loopTo = Strings.Len(sText);
            for (i = 1; i <= loopTo; i++)
            {
                if (Strings.Mid(sText, i, 1) == " ")
                {
                    sVar1 = sVar1 + (char)Conversions.ToInteger(sVar2);
                    sVar2 = "";
                }
                else
                {
                    sVar2 = sVar2 + Strings.Mid(sText, i, 1);
                }
            }

            if (!string.IsNullOrEmpty(sVar2))
            {
                sVar1 = sVar1 + (char)Conversions.ToInteger(sVar2);
            }

            sVar1 = Strings.StrReverse(sVar1);
            var loopTo1 = Strings.Len(sVar1);
            for (i = 1; i <= loopTo1; i++)
                sVar3 = sVar3 + (char)(Strings.Asc(Strings.Mid(sVar1, i, 1)) - 10);
            DecryptRet = sVar3;
            return DecryptRet;
        }
    }
}