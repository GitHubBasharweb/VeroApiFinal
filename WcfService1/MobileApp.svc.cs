using HttpMultipartParser;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace API_WCF_Mobile
{
    //NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "MobileApp" in code, svc and config file together.
    //NOTE: In order to launch WCF Test Client for testing this service, please select MobileApp.svc or MobileApp.svc.cs at the Solution Explorer and start debugging.
    public class MobileApp : IMobileApp
    {
        public string DecryptString(string cipherText)
        {
            //cipherText = cipherText
            //    .Replace("-", "+")
            //    .Replace("_", "/");

            //switch (cipherText.Length % 4)
            //{
            //    case 2: cipherText += "=="; break;
            //    case 3: cipherText += "="; break;
            //}

            //byte[] iv = new byte[16];
            //byte[] buffer = Convert.FromBase64String(cipherText);

            //using (Aes aes = Aes.Create())
            //{
            //    aes.Key = Encoding.UTF8.GetBytes("hyddhrii%2moi43Hd5%%hyddhrii%2mo");
            //    aes.IV = iv;

            //    using (var decryptor = aes.CreateDecryptor())
            //    using (var ms = new MemoryStream(buffer))
            //    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
            //    using (var sr = new StreamReader(cs))
            //    {
            //        return sr.ReadToEnd();
            //    }
            //}
            return cipherText;

        }

      
        public string EncryptString(string plainText)
        {
            //byte[] iv = new byte[16];
            //byte[] encrypted;

            //using (Aes aes = Aes.Create())
            //{
            //    aes.Key = Encoding.UTF8.GetBytes("hyddhrii%2moi43Hd5%%hyddhrii%2mo");
            //    aes.IV = iv;

            //    using (var encryptor = aes.CreateEncryptor())
            //    using (var ms = new MemoryStream())
            //    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            //    using (var sw = new StreamWriter(cs))
            //    {
            //        sw.Write(plainText);
            //        sw.Close();
            //        encrypted = ms.ToArray();
            //    }
            //}

            //// URL-safe Base64
            //return Convert.ToBase64String(encrypted)
            //    .Replace("+", "-")
            //    .Replace("/", "_")
            //    .TrimEnd('=');


            return plainText;

        }

        public Buyer Login(string Email, string Password)
        {
            string EmailDec = DecryptString(Email);
            string PasswordDec = DecryptString(Password);
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@" select  * from [ResultsFrom2Tables] WHERE  (Email = '" + EmailDec + "') AND (Pass = '" + PasswordDec + "')");
            string ContractPath = "https://veroshipping.com/Upload/Buyer/" + dt.Rows[0]["MyContract"].ToString();
            string PassportPath = "https://veroshipping.com/Upload/Buyer/" + dt.Rows[0]["Passport"].ToString();
            Buyer results = new Buyer(dt.Rows[0]["Id"].ToString(), dt.Rows[0]["UserName"].ToString(), dt.Rows[0]["Email"].ToString(), dt.Rows[0]["Pass"].ToString(), dt.Rows[0]["Credit"].ToString(), dt.Rows[0]["Phone"].ToString(), dt.Rows[0]["MyAddress"].ToString(), dt.Rows[0]["Country"].ToString(), PassportPath, ContractPath, dt.Rows[0]["Ident"].ToString(), dt.Rows[0]["FinancialPass"].ToString(),Convert.ToBoolean(dt.Rows[0]["MobileActive"].ToString()));
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }

        public string TestEncrypt(string text)
        {
            return EncryptString(text);
        }

        public string TestDecrypt(string text)
        {
            return DecryptString(text);
        }


        public BillToInformation ViewBillToInformation(string BuyerId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_Buyer where Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId)));
            BillToInformation results = new BillToInformation(dt.Rows[0]["Fld_Name"].ToString(), dt.Rows[0]["Fld_Email"].ToString(), dt.Rows[0]["Fld_Adress"].ToString(), dt.Rows[0]["Fld_Country"].ToString(), dt.Rows[0]["Fld_Phone"].ToString());
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public BillToInformation CustomerViewBillToInformation(string BuyerId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_AgentCustomer where Fld_AgentCustomer=" + Convert.ToInt32(DecryptString(BuyerId)));
            BillToInformation results = new BillToInformation(dt.Rows[0]["Fld_Name"].ToString(), dt.Rows[0]["Fld_Email"].ToString(), dt.Rows[0]["Fld_Adress"].ToString(), dt.Rows[0]["Fld_Country"].ToString(), dt.Rows[0]["Fld_Phone"].ToString());
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public BankInformation ViewBankInformation(string BuyerId, string Identity)
        {
            BankInformation results = new BankInformation("");
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"
SELECT * from tbl_page where fld_pageid=49");
            string generalBankInfo = dt.Rows[0]["Fld_PageDetailEn"].ToString();
            if (DecryptString(Identity) == "2")
            {
                results = new BankInformation(generalBankInfo);
            }
            else if (DecryptString(Identity) == "1")
            {
                string agentBankInfo = null;
                DataTable dtBuyer = PFUCommonCLass.Common.GetDataTableModify("select * from tbl_agentcustomer inner join tbl_buyer on tbl_agentcustomer.fld_buyerid=tbl_buyer.fld_buyerid where tbl_agentcustomer.fld_agentcustomer=" + Convert.ToInt32(DecryptString(BuyerId)));
                if (dtBuyer.Rows.Count > 0)
                {
                    agentBankInfo = dtBuyer.Rows[0]["Fld_BankInfo"].ToString();
                }
                if (string.IsNullOrEmpty(agentBankInfo))
                {
                    results = new BankInformation(generalBankInfo);
                    return results;
                }
                else
                {
                    results = new BankInformation(agentBankInfo);
                }
            }
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
            return results;
        }
        public Alert ViewOneAlert(string AlertId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT    * from tbl_alert where Fld_AlertId=" + Convert.ToInt32(AlertId));
            Alert results = new Alert(dt.Rows[0]["Fld_AlertId"].ToString(), dt.Rows[0]["Fld_Name"].ToString());
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<Alert> ViewAllAlert()
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT    * from tbl_alert ");
            List<Alert> results = new List<Alert>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                results.Add(new Alert(dt.Rows[i]["Fld_AlertId"].ToString(), dt.Rows[i]["Fld_Name"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public void InsertAlert(string Name)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"Insert into tbl_alert
 (Fld_Name) values ('" + Name + "')");
            //Alert results = new Alert(dt.Rows[0]["Fld_AlertId"].ToString(), dt.Rows[0]["Fld_Name"].ToString());
            //return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<News> ViewAllNews()
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT       
top(3) * from Tbl_Adv
					order by Fld_NewsId desc ");
            string ImagePath;
            List<News> results = new List<News>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/Adv/" + dt.Rows[i]["Fld_News_Pic"].ToString();
                results.Add(new News(dt.Rows[i]["Fld_NewsId"].ToString(), dt.Rows[i]["Fld_NewsTitleEn"].ToString(), Convert.ToDateTime(dt.Rows[i]["Fld_Date"].ToString()).ToShortDateString(), "", ImagePath));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public News ViewOneNews(string NewsId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT       
 * from Tbl_Adv
				 where Fld_NewsId=" + Convert.ToInt32(DecryptString(NewsId)));
            string ImagePath;
            ImagePath = "https://veroshipping.com/Upload/Adv/" + dt.Rows[0]["Fld_News_Pic"].ToString();
            News results = new News(dt.Rows[0]["Fld_NewsId"].ToString(), dt.Rows[0]["Fld_NewsTitleEn"].ToString(), Convert.ToDateTime(dt.Rows[0]["Fld_Date"].ToString()).ToShortDateString(), dt.Rows[0]["Fld_NewsBodyEn"].ToString(), ImagePath);
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public Buyer Profile(string BuyerId, string Identity)
        {
            if (DecryptString(Identity) == "1")
            {
                DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"
SELECT 
 Tbl_AgentCustomer.Fld_Email as Email,
 Tbl_AgentCustomer.Fld_Password as Pass,
 Tbl_AgentCustomer.Fld_AgentCustomer as Id,
 Tbl_AgentCustomer.Fld_Name as UserName,
 Tbl_AgentCustomer.Fld_Phone as Phone,
 Tbl_AgentCustomer.Fld_Country as Country,
 Tbl_AgentCustomer.Fld_Adress as MyAddress,
 Tbl_AgentCustomer.Fld_Credit as Credit,
  Tbl_AgentCustomer.Fld_Contract as MyContract,
 Tbl_AgentCustomer.Fld_Pass as Passport, Tbl_AgentCustomer.Fld_MobileActive as MobileActive,
1 as Ident
FROM           Tbl_AgentCustomer
where 
 Tbl_AgentCustomer.Fld_AgentCustomer=" + Convert.ToInt32(DecryptString(BuyerId)));
                string ContractPath = "https://veroshipping.com/Upload/AgentCustomer/" + dt.Rows[0]["MyContract"].ToString();
                string PassportPath = "https://veroshipping.com/Upload/AgentCustomer/" + dt.Rows[0]["Passport"].ToString();
                Buyer results = new Buyer(dt.Rows[0]["Id"].ToString(), dt.Rows[0]["UserName"].ToString(), dt.Rows[0]["Email"].ToString(), dt.Rows[0]["Pass"].ToString(), dt.Rows[0]["Credit"].ToString(), dt.Rows[0]["Phone"].ToString(), dt.Rows[0]["MyAddress"].ToString(), dt.Rows[0]["Country"].ToString(), PassportPath, ContractPath, dt.Rows[0]["Ident"].ToString(), "",Convert.ToBoolean(dt.Rows[0]["MobileActive"].ToString()));
                return results;
            }
            else
            {
                DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"
SELECT 
Tbl_Buyer.Fld_Email as Email,
 Tbl_Buyer.Fld_Password as Pass,
 Tbl_Buyer.Fld_BuyerId as Id,
 Tbl_Buyer.Fld_Name as UserName,
Tbl_Buyer.Fld_Phone as Phone,
Tbl_Buyer.Fld_Country as Country,
Tbl_Buyer.Fld_Adress as MyAddress,
 Tbl_Buyer.Fld_Credit as Credit,
Tbl_Buyer.Fld_Contract as MyContract,
Tbl_Buyer.Fld_Pass as Passport,2 as Ident,Tbl_Buyer.Fld_MobileActive as MobileActive,
FROM           Tbl_Buyer
where
Tbl_Buyer.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId)));
                string ContractPath = "https://veroshipping.com/Upload/Buyer/" + dt.Rows[0]["MyContract"].ToString();
                string PassportPath = "https://veroshipping.com/Upload/Buyer/" + dt.Rows[0]["Passport"].ToString();
                Buyer results = new Buyer(dt.Rows[0]["Id"].ToString(), dt.Rows[0]["UserName"].ToString(), dt.Rows[0]["Email"].ToString(), dt.Rows[0]["Pass"].ToString(), dt.Rows[0]["Credit"].ToString(), dt.Rows[0]["Phone"].ToString(), dt.Rows[0]["MyAddress"].ToString(), dt.Rows[0]["Country"].ToString(), PassportPath, ContractPath, dt.Rows[0]["Ident"].ToString(), "", Convert.ToBoolean(dt.Rows[0]["MobileActive"].ToString()));
                return results;
            }
        }
        public OneCar ViewOneCar(string CarId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT       Tbl_Vehicle.Fld_CarId, Tbl_Vehicle.Fld_Color, Tbl_Vehicle.Fld_Engine, Tbl_Vehicle.Fld_VIN, Tbl_Vehicle.Fld_Lot
, Tbl_Vehicle.Fld_AuctionId, Tbl_Vehicle.Fld_CarStatusId, Tbl_Vehicle.Fld_CatId, 
                         Tbl_Vehicle.Fld_CityId, Tbl_Vehicle.Fld_DestinationId, Tbl_Vehicle.Fld_LoadingPortId, Tbl_Vehicle.Fld_PrivacyId, Tbl_Vehicle.Fld_TitleStatusId, Tbl_Vehicle.Fld_YearId, Tbl_Vehicle.Fld_BuyerId, Tbl_Vehicle.Fld_BranchId, 
                         Tbl_Vehicle.Fld_KeyNumber, Tbl_Vehicle.Fld_Pic,Tbl_Vehicle.Fld_PurchaseDate,Tbl_Vehicle.FromDispatch,Tbl_Vehicle.Fld_ContainerNumber,Tbl_Vehicle.Fld_ColorId,
Tbl_Year.Fld_YearId AS Expr1, Tbl_Year.Fld_Year, Tbl_LoadingPort.Fld_LoadingPortId AS Expr3, 
                         Tbl_LoadingPort.Fld_LoadingPortName, Tbl_Destination.Fld_DestinationId AS Expr4, Tbl_Destination.Fld_DestinationName, Tbl_CarStatus.Fld_CarStatusId AS Expr5, Tbl_CarStatus.Fld_CarStatus, 
                         Tbl_Category.Fld_CatId AS Expr6, Tbl_Category.Fld_CatName, Tbl_Buyer.Fld_BuyerId AS Expr7, Tbl_Buyer.Fld_Name, Tbl_City.Fld_CityId AS Expr8, Tbl_City.Fld_CityName,
Tbl_TitleStatus.Fld_TitleStatus, Tbl_Vehicle.Fld_Price,Tbl_Vehicle.ToDispatch,
Tbl_Auction.Fld_AuctionName
FROM            Tbl_Vehicle INNER JOIN
                         Tbl_Year ON Tbl_Vehicle.Fld_YearId = Tbl_Year.Fld_YearId INNER JOIN
                         Tbl_LoadingPort ON Tbl_Vehicle.Fld_LoadingPortId = Tbl_LoadingPort.Fld_LoadingPortId INNER JOIN
                         Tbl_Destination ON Tbl_Vehicle.Fld_DestinationId = Tbl_Destination.Fld_DestinationId INNER JOIN
                         Tbl_Category ON Tbl_Vehicle.Fld_CatId = Tbl_Category.Fld_CatId INNER JOIN
                         Tbl_CarStatus ON Tbl_Vehicle.Fld_CarStatusId = Tbl_CarStatus.Fld_CarStatusId INNER JOIN
                         Tbl_Buyer ON Tbl_Vehicle.Fld_BuyerId = Tbl_Buyer.Fld_BuyerId INNER JOIN
                         Tbl_City ON Tbl_Vehicle.Fld_CityId = Tbl_City.Fld_CityId INNER JOIN
 Tbl_Auction ON Tbl_Vehicle.Fld_AuctionId = Tbl_Auction.Fld_AuctionId INNER JOIN
  Tbl_TitleStatus ON Tbl_Vehicle.Fld_TitleStatusId = Tbl_TitleStatus.Fld_TitleStatusId
						 Where  Tbl_Vehicle.Fld_CarId =" + Convert.ToInt32(DecryptString(CarId)));
            DataTable dtCon = PFUCommonCLass.Common.GetDataTableModify(@"select Tbl_Container.*,Tbl_ShippingLines.Fld_LineName
from Tbl_Container 
inner join
Tbl_ShippingLines
on
Tbl_Container.Fld_LineId=Tbl_ShippingLines.Fld_LineId
where 
Fld_ContainerNumber='" + dt.Rows[0]["Fld_ContainerNumber"].ToString() + "'");
            string ContainerNumber = dt.Rows[0]["Fld_ContainerNumber"].ToString();
            string BookingNumber = "";
            string DepartureDate = "";
            string ArrivalDate = "";
            string ShippingLine = "";
            if (dtCon.Rows.Count > 0)
            {
                BookingNumber = dtCon.Rows[0]["Fld_BookingNumber"].ToString();
                DepartureDate = Convert.ToDateTime(dtCon.Rows[0]["Fld_DepartureDate"].ToString()).ToShortDateString();
                ArrivalDate = Convert.ToDateTime(dtCon.Rows[0]["Fld_ArrivalDate"].ToString()).ToShortDateString();
                ShippingLine = dtCon.Rows[0]["Fld_LineName"].ToString();
            }
            string type = dt.Rows[0]["Fld_Year"].ToString() + " " + dt.Rows[0]["Fld_CatName"].ToString();
            OneCar results = new OneCar(dt.Rows[0]["Fld_CarId"].ToString(), type, dt.Rows[0]["Fld_AuctionName"].ToString(), dt.Rows[0]["Fld_TitleStatus"].ToString(), dt.Rows[0]["Fld_CityName"].ToString(), dt.Rows[0]["Fld_CarStatus"].ToString(), dt.Rows[0]["Fld_CatName"].ToString(), dt.Rows[0]["Fld_Year"].ToString(), dt.Rows[0]["Fld_Lot"].ToString(), dt.Rows[0]["Fld_Vin"].ToString(), dt.Rows[0]["Fld_KeyNumber"].ToString(), dt.Rows[0]["Fld_Color"].ToString(),
                dt.Rows[0]["Fld_Engine"].ToString(),
             dt.Rows[0]["Fld_Price"].ToString(),
            Convert.ToDateTime(dt.Rows[0]["FromDispatch"].ToString()).ToShortDateString(),
         Convert.ToDateTime(dt.Rows[0]["Fld_PurchaseDate"].ToString()).ToShortDateString(),
           Convert.ToDateTime(dt.Rows[0]["ToDispatch"].ToString()).ToShortDateString(),
              dt.Rows[0]["Fld_DestinationName"].ToString(),
               dt.Rows[0]["Fld_LoadingPortName"].ToString(),
               ContainerNumber, BookingNumber,
               DepartureDate,
               ArrivalDate,
               ShippingLine);
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public OneCar ViewExternalSearch(string SearchTerm)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT       Tbl_Vehicle.Fld_CarId, Tbl_Vehicle.Fld_Color, Tbl_Vehicle.Fld_Engine, Tbl_Vehicle.Fld_VIN, Tbl_Vehicle.Fld_Lot
, Tbl_Vehicle.Fld_AuctionId, Tbl_Vehicle.Fld_CarStatusId, Tbl_Vehicle.Fld_CatId, 
                         Tbl_Vehicle.Fld_CityId, Tbl_Vehicle.Fld_DestinationId, Tbl_Vehicle.Fld_LoadingPortId, Tbl_Vehicle.Fld_PrivacyId, Tbl_Vehicle.Fld_TitleStatusId, Tbl_Vehicle.Fld_YearId, Tbl_Vehicle.Fld_BuyerId, Tbl_Vehicle.Fld_BranchId, 
                         Tbl_Vehicle.Fld_KeyNumber, Tbl_Vehicle.Fld_Pic,Tbl_Vehicle.Fld_PurchaseDate,Tbl_Vehicle.FromDispatch,Tbl_Vehicle.Fld_ContainerNumber,Tbl_Vehicle.Fld_ColorId,
Tbl_Year.Fld_YearId AS Expr1, Tbl_Year.Fld_Year, Tbl_LoadingPort.Fld_LoadingPortId AS Expr3, 
                         Tbl_LoadingPort.Fld_LoadingPortName, Tbl_Destination.Fld_DestinationId AS Expr4, Tbl_Destination.Fld_DestinationName, Tbl_CarStatus.Fld_CarStatusId AS Expr5, Tbl_CarStatus.Fld_CarStatus, 
                         Tbl_Category.Fld_CatId AS Expr6, Tbl_Category.Fld_CatName, Tbl_Buyer.Fld_BuyerId AS Expr7, Tbl_Buyer.Fld_Name, Tbl_City.Fld_CityId AS Expr8, Tbl_City.Fld_CityName,
Tbl_TitleStatus.Fld_TitleStatus, Tbl_Vehicle.Fld_Price,Tbl_Vehicle.ToDispatch,
Tbl_Auction.Fld_AuctionName
FROM            Tbl_Vehicle INNER JOIN
                         Tbl_Year ON Tbl_Vehicle.Fld_YearId = Tbl_Year.Fld_YearId INNER JOIN
                         Tbl_LoadingPort ON Tbl_Vehicle.Fld_LoadingPortId = Tbl_LoadingPort.Fld_LoadingPortId INNER JOIN
                         Tbl_Destination ON Tbl_Vehicle.Fld_DestinationId = Tbl_Destination.Fld_DestinationId INNER JOIN
                         Tbl_Category ON Tbl_Vehicle.Fld_CatId = Tbl_Category.Fld_CatId INNER JOIN
                         Tbl_CarStatus ON Tbl_Vehicle.Fld_CarStatusId = Tbl_CarStatus.Fld_CarStatusId INNER JOIN
                         Tbl_Buyer ON Tbl_Vehicle.Fld_BuyerId = Tbl_Buyer.Fld_BuyerId INNER JOIN
                         Tbl_City ON Tbl_Vehicle.Fld_CityId = Tbl_City.Fld_CityId INNER JOIN
 Tbl_Auction ON Tbl_Vehicle.Fld_AuctionId = Tbl_Auction.Fld_AuctionId INNER JOIN
  Tbl_TitleStatus ON Tbl_Vehicle.Fld_TitleStatusId = Tbl_TitleStatus.Fld_TitleStatusId
						 Where  
Tbl_Vehicle.Fld_VIN='" + DecryptString(SearchTerm) + "' or Tbl_Vehicle.Fld_Lot ='" + DecryptString(SearchTerm) + "' ");
            DataTable dtCon = PFUCommonCLass.Common.GetDataTableModify(@"select Tbl_Container.*,Tbl_ShippingLines.Fld_LineName
from Tbl_Container 
inner join
Tbl_ShippingLines
on
Tbl_Container.Fld_LineId=Tbl_ShippingLines.Fld_LineId
where 
Fld_ContainerNumber='" + dt.Rows[0]["Fld_ContainerNumber"].ToString() + "'");
            string ContainerNumber = dt.Rows[0]["Fld_ContainerNumber"].ToString();
            string BookingNumber = "";
            string DepartureDate = "";
            string ArrivalDate = "";
            string ShippingLine = "";
            if (dtCon.Rows.Count > 0)
            {
                BookingNumber = dtCon.Rows[0]["Fld_BookingNumber"].ToString();
                DepartureDate = Convert.ToDateTime(dtCon.Rows[0]["Fld_DepartureDate"].ToString()).ToShortDateString();
                ArrivalDate = Convert.ToDateTime(dtCon.Rows[0]["Fld_ArrivalDate"].ToString()).ToShortDateString();
                ShippingLine = dtCon.Rows[0]["Fld_LineName"].ToString();
            }
            string type = dt.Rows[0]["Fld_Year"].ToString() + " " + dt.Rows[0]["Fld_CatName"].ToString();
            OneCar results = new OneCar(dt.Rows[0]["Fld_CarId"].ToString(), type, dt.Rows[0]["Fld_AuctionName"].ToString(), dt.Rows[0]["Fld_TitleStatus"].ToString(), dt.Rows[0]["Fld_CityName"].ToString(), dt.Rows[0]["Fld_CarStatus"].ToString(), dt.Rows[0]["Fld_CatName"].ToString(), dt.Rows[0]["Fld_Year"].ToString(), dt.Rows[0]["Fld_Lot"].ToString(), dt.Rows[0]["Fld_Vin"].ToString(), dt.Rows[0]["Fld_KeyNumber"].ToString(), dt.Rows[0]["Fld_Color"].ToString(),
                dt.Rows[0]["Fld_Engine"].ToString(),
             dt.Rows[0]["Fld_Price"].ToString(),
            Convert.ToDateTime(dt.Rows[0]["FromDispatch"].ToString()).ToShortDateString(),
         Convert.ToDateTime(dt.Rows[0]["Fld_PurchaseDate"].ToString()).ToShortDateString(),
           Convert.ToDateTime(dt.Rows[0]["ToDispatch"].ToString()).ToShortDateString(),
              dt.Rows[0]["Fld_DestinationName"].ToString(),
               dt.Rows[0]["Fld_LoadingPortName"].ToString(),
               ContainerNumber, BookingNumber,
               DepartureDate,
               ArrivalDate,
               ShippingLine);
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllCars> ViewAllCars(string BuyerId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT    top(50)    Tbl_Vehicle.Fld_CarId, Tbl_Vehicle.Fld_Color, Tbl_Vehicle.Fld_Engine, Tbl_Vehicle.Fld_VIN, Tbl_Vehicle.Fld_Lot
, Tbl_Vehicle.Fld_AuctionId, Tbl_Vehicle.Fld_CarStatusId, Tbl_Vehicle.Fld_CatId, 
                         Tbl_Vehicle.Fld_CityId, Tbl_Vehicle.Fld_DestinationId, Tbl_Vehicle.Fld_LoadingPortId, Tbl_Vehicle.Fld_PrivacyId, Tbl_Vehicle.Fld_TitleStatusId, Tbl_Vehicle.Fld_YearId, Tbl_Vehicle.Fld_BuyerId, Tbl_Vehicle.Fld_BranchId, 
                         Tbl_Vehicle.Fld_KeyNumber, Tbl_Vehicle.Fld_Pic,Tbl_Vehicle.Fld_PurchaseDate,Tbl_Vehicle.FromDispatch,Tbl_Vehicle.Fld_ContainerNumber,Tbl_Vehicle.Fld_ColorId,
Tbl_Year.Fld_YearId AS Expr1, Tbl_Year.Fld_Year, Tbl_LoadingPort.Fld_LoadingPortId AS Expr3, 
                         Tbl_LoadingPort.Fld_LoadingPortName, Tbl_Destination.Fld_DestinationId AS Expr4, Tbl_Destination.Fld_DestinationName, Tbl_CarStatus.Fld_CarStatusId AS Expr5, Tbl_CarStatus.Fld_CarStatus, 
                         Tbl_Category.Fld_CatId AS Expr6, Tbl_Category.Fld_CatName, Tbl_Buyer.Fld_BuyerId AS Expr7, Tbl_Buyer.Fld_Name, Tbl_City.Fld_CityId AS Expr8, Tbl_City.Fld_CityName,
Tbl_TitleStatus.Fld_TitleStatus
FROM            Tbl_Vehicle INNER JOIN
                         Tbl_Year ON Tbl_Vehicle.Fld_YearId = Tbl_Year.Fld_YearId INNER JOIN
                         Tbl_LoadingPort ON Tbl_Vehicle.Fld_LoadingPortId = Tbl_LoadingPort.Fld_LoadingPortId INNER JOIN
                         Tbl_Destination ON Tbl_Vehicle.Fld_DestinationId = Tbl_Destination.Fld_DestinationId INNER JOIN
                         Tbl_Category ON Tbl_Vehicle.Fld_CatId = Tbl_Category.Fld_CatId INNER JOIN
                         Tbl_CarStatus ON Tbl_Vehicle.Fld_CarStatusId = Tbl_CarStatus.Fld_CarStatusId INNER JOIN
                         Tbl_Buyer ON Tbl_Vehicle.Fld_BuyerId = Tbl_Buyer.Fld_BuyerId INNER JOIN
                         Tbl_City ON Tbl_Vehicle.Fld_CityId = Tbl_City.Fld_CityId INNER JOIN
  Tbl_TitleStatus ON Tbl_Vehicle.Fld_TitleStatusId = Tbl_TitleStatus.Fld_TitleStatusId
						 Where  Tbl_Vehicle.Fld_BuyerId =" + Convert.ToInt32(DecryptString(BuyerId)) + " order by  Tbl_Vehicle.Fld_CarId desc");
            string ImagePath;
            string type;
            List<AllCars> results = new List<AllCars>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/Vehicle/" + dt.Rows[i]["Fld_Pic"].ToString();
                type = dt.Rows[i]["Fld_Year"].ToString() + dt.Rows[i]["Fld_CatName"].ToString();
                results.Add(new AllCars(dt.Rows[i]["Fld_CarId"].ToString(), type, dt.Rows[i]["Fld_Vin"].ToString(), dt.Rows[i]["Fld_Lot"].ToString(), Convert.ToDateTime(dt.Rows[i]["FromDispatch"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_CityName"].ToString(), dt.Rows[i]["Fld_LoadingPortName"].ToString(), dt.Rows[i]["Fld_TitleStatus"].ToString(), dt.Rows[i]["Fld_CarStatus"].ToString(), ImagePath));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllCars> CustomerViewAllCars(string BuyerId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT    top(50)    Tbl_Vehicle.Fld_CarId, Tbl_Vehicle.Fld_Color, Tbl_Vehicle.Fld_Engine, Tbl_Vehicle.Fld_VIN, Tbl_Vehicle.Fld_Lot
, Tbl_Vehicle.Fld_AuctionId, Tbl_Vehicle.Fld_CarStatusId, Tbl_Vehicle.Fld_CatId, 
                         Tbl_Vehicle.Fld_CityId, Tbl_Vehicle.Fld_DestinationId, Tbl_Vehicle.Fld_LoadingPortId, Tbl_Vehicle.Fld_PrivacyId, Tbl_Vehicle.Fld_TitleStatusId, Tbl_Vehicle.Fld_YearId, Tbl_Vehicle.Fld_BuyerId, Tbl_Vehicle.Fld_BranchId, 
                         Tbl_Vehicle.Fld_KeyNumber, Tbl_Vehicle.Fld_Pic,Tbl_Vehicle.Fld_PurchaseDate,Tbl_Vehicle.FromDispatch,Tbl_Vehicle.Fld_ContainerNumber,Tbl_Vehicle.Fld_ColorId,
Tbl_Year.Fld_YearId AS Expr1, Tbl_Year.Fld_Year, Tbl_LoadingPort.Fld_LoadingPortId AS Expr3, 
                         Tbl_LoadingPort.Fld_LoadingPortName, Tbl_Destination.Fld_DestinationId AS Expr4, Tbl_Destination.Fld_DestinationName, Tbl_CarStatus.Fld_CarStatusId AS Expr5, Tbl_CarStatus.Fld_CarStatus, 
                         Tbl_Category.Fld_CatId AS Expr6, Tbl_Category.Fld_CatName, Tbl_Buyer.Fld_BuyerId AS Expr7, Tbl_Buyer.Fld_Name, Tbl_City.Fld_CityId AS Expr8, Tbl_City.Fld_CityName,
Tbl_TitleStatus.Fld_TitleStatus
FROM            Tbl_Vehicle INNER JOIN
                         Tbl_Year ON Tbl_Vehicle.Fld_YearId = Tbl_Year.Fld_YearId INNER JOIN
                         Tbl_LoadingPort ON Tbl_Vehicle.Fld_LoadingPortId = Tbl_LoadingPort.Fld_LoadingPortId INNER JOIN
                         Tbl_Destination ON Tbl_Vehicle.Fld_DestinationId = Tbl_Destination.Fld_DestinationId INNER JOIN
                         Tbl_Category ON Tbl_Vehicle.Fld_CatId = Tbl_Category.Fld_CatId INNER JOIN
                         Tbl_CarStatus ON Tbl_Vehicle.Fld_CarStatusId = Tbl_CarStatus.Fld_CarStatusId INNER JOIN
                         Tbl_Buyer ON Tbl_Vehicle.Fld_BuyerId = Tbl_Buyer.Fld_BuyerId INNER JOIN
                         Tbl_City ON Tbl_Vehicle.Fld_CityId = Tbl_City.Fld_CityId INNER JOIN
  Tbl_TitleStatus ON Tbl_Vehicle.Fld_TitleStatusId = Tbl_TitleStatus.Fld_TitleStatusId
						 Where  Tbl_Vehicle.Fld_AgentCustomer=" + Convert.ToInt32(DecryptString(BuyerId)) + " order by  Tbl_Vehicle.Fld_CarId desc");
            string ImagePath;
            string type;
            List<AllCars> results = new List<AllCars>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/Vehicle/" + dt.Rows[i]["Fld_Pic"].ToString();
                type = dt.Rows[i]["Fld_Year"].ToString() + dt.Rows[i]["Fld_CatName"].ToString();
                results.Add(new AllCars(dt.Rows[i]["Fld_CarId"].ToString(), type, dt.Rows[i]["Fld_Vin"].ToString(), dt.Rows[i]["Fld_Lot"].ToString(), Convert.ToDateTime(dt.Rows[i]["FromDispatch"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_CityName"].ToString(), dt.Rows[i]["Fld_LoadingPortName"].ToString(), dt.Rows[i]["Fld_TitleStatus"].ToString(), dt.Rows[i]["Fld_CarStatus"].ToString(), ImagePath));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllInvoices> ViewAllInvoices(string BuyerId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"
SELECT distinct top(50) Tbl_Invoices.Fld_ID,Tbl_Invoices.Fld_RandomNumber,Tbl_Invoices.Fld_Date,Tbl_Invoices.Fld_BuyerId,
 Tbl_Invoices.Fld_InvoiceTypeId,Tbl_Invoices.Fld_ContainerNumber ,Tbl_Invoices.Fld_BranchId
 FROM            Tbl_Vehicle  right outer JOIN
                          Tbl_Invoices
 on Tbl_Invoices.Fld_CarId=Tbl_Vehicle.Fld_CarId
  left outer JOIN
                          Tbl_Boxes
 on Tbl_Invoices.Fld_BoxId=Tbl_Boxes.Fld_BoxId
					where
			(Tbl_Invoices.Fld_BoxId=-1
              and Tbl_Invoices.Fld_CarId=-1 and Tbl_Invoices.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId))
                  + " ) or(  Tbl_Vehicle.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId))
           + ") or (	 Tbl_Boxes.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId)) +
            " ) GROUP BY Tbl_Invoices.Fld_ID,Tbl_Invoices.Fld_RandomNumber,Tbl_Invoices.Fld_Date,Tbl_Invoices.Fld_BuyerId,Tbl_Invoices.Fld_InvoiceTypeId,Tbl_Invoices.Fld_ContainerNumber ,Tbl_Invoices.Fld_BranchId order by Tbl_Invoices.Fld_BranchId desc ");
            List<AllInvoices> results = new List<AllInvoices>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataTable dtInv2 = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_Invoices where Fld_ID='" + dt.Rows[i]["Fld_ID"].ToString() + "'");
                int price = 0;
                int del = 0;
                int shi = 0;
                int deal = 0;
                int sto = 0;
                int load = 0;
                int late = 0;
                int ins = 0;
                int totalFees = 0;
                //  int remain = 0;
                foreach (DataRow dr in dtInv2.Rows)
                {
                    price += Convert.ToInt32(dr["Fld_PriceAfter"].ToString());
                    del += Convert.ToInt32(dr["Fld_DeliveryAfter"].ToString());
                    shi += Convert.ToInt32(dr["Fld_ShippingAfter"].ToString());
                    deal += Convert.ToInt32(dr["Fld_DealerAfter"].ToString());
                    sto += Convert.ToInt32(dr["Fld_StorageAfter"].ToString());
                    load += Convert.ToInt32(dr["Fld_LoadingAfter"].ToString());
                    late += Convert.ToInt32(dr["Fld_LateAfter"].ToString());
                    ins += Convert.ToInt32(dr["Fld_InsuranceAfter"].ToString());
                    totalFees += Convert.ToInt32(dr["Fld_TotalFees"].ToString());
                    //   remain += Convert.ToInt32(dr["Fld_Remain"].ToString());
                }
                int remain = Convert.ToInt32(dtInv2.Rows[0]["Fld_Remain"].ToString());
                int paid = totalFees - remain;
                string InvoiceTypeId = dt.Rows[i]["Fld_InvoiceTypeId"].ToString();
                DataTable dtInvoiceType = PFUCommonCLass.Common.GetDataTableModify(@"
SELECT * from tbl_invoicetype where fld_invoicetypeid=" + Convert.ToInt32(InvoiceTypeId));
                results.Add(new AllInvoices(Convert.ToDateTime(dt.Rows[i]["Fld_Date"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_ID"].ToString(), dtInvoiceType.Rows[0]["Fld_InvoiceType"].ToString(), totalFees.ToString(), paid.ToString(), remain.ToString(), dt.Rows[i]["Fld_RandomNumber"].ToString(), dt.Rows[i]["Fld_ContainerNumber"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllInvoices> ViewAllInvoicesByStatus(string BuyerId, string StatusId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"
SELECT distinct Tbl_Invoices.Fld_ID,Tbl_Invoices.Fld_RandomNumber,Tbl_Invoices.Fld_Date,Tbl_Invoices.Fld_BuyerId,
 Tbl_Invoices.Fld_InvoiceTypeId,Tbl_Invoices.Fld_ContainerNumber ,Tbl_Invoices.Fld_BranchId
  FROM            Tbl_Vehicle  right outer JOIN
                          Tbl_Invoices
 on Tbl_Invoices.Fld_CarId=Tbl_Vehicle.Fld_CarId
  left outer JOIN
                          Tbl_Boxes
 on Tbl_Invoices.Fld_BoxId=Tbl_Boxes.Fld_BoxId
					where
			(Tbl_Invoices.Fld_BoxId=-1
              and Tbl_Invoices.Fld_CarId=-1 and Tbl_Invoices.Fld_InvoiceTypeId=" + Convert.ToInt32(DecryptString(StatusId))
+ " and Tbl_Invoices.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId))
              + " ) or (  Tbl_Vehicle.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId))
           + "and Tbl_Invoices.Fld_InvoiceTypeId=" + Convert.ToInt32(DecryptString(StatusId))
     + ") or (	  Tbl_Boxes.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId))
      + "  and Tbl_Invoices.Fld_InvoiceTypeId=" + Convert.ToInt32(DecryptString(StatusId))
  + ") GROUP BY Tbl_Invoices.Fld_ID,Tbl_Invoices.Fld_RandomNumber,Tbl_Invoices.Fld_Date,Tbl_Invoices.Fld_BuyerId,Tbl_Invoices.Fld_InvoiceTypeId,Tbl_Invoices.Fld_ContainerNumber ,Tbl_Invoices.Fld_BranchId order by Fld_ID desc");
            List<AllInvoices> results = new List<AllInvoices>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataTable dtInv2 = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_Invoices where Fld_ID='" + dt.Rows[i]["Fld_ID"].ToString() + "'");
                int price = 0;
                int del = 0;
                int shi = 0;
                int deal = 0;
                int sto = 0;
                int load = 0;
                int late = 0;
                int ins = 0;
                int totalFees = 0;
                //  int remain = 0;
                foreach (DataRow dr in dtInv2.Rows)
                {
                    price += Convert.ToInt32(dr["Fld_PriceAfter"].ToString());
                    del += Convert.ToInt32(dr["Fld_DeliveryAfter"].ToString());
                    shi += Convert.ToInt32(dr["Fld_ShippingAfter"].ToString());
                    deal += Convert.ToInt32(dr["Fld_DealerAfter"].ToString());
                    sto += Convert.ToInt32(dr["Fld_StorageAfter"].ToString());
                    load += Convert.ToInt32(dr["Fld_LoadingAfter"].ToString());
                    late += Convert.ToInt32(dr["Fld_LateAfter"].ToString());
                    ins += Convert.ToInt32(dr["Fld_InsuranceAfter"].ToString());
                    totalFees += Convert.ToInt32(dr["Fld_TotalFees"].ToString());
                    //   remain += Convert.ToInt32(dr["Fld_Remain"].ToString());
                }
                int remain = Convert.ToInt32(dtInv2.Rows[0]["Fld_Remain"].ToString());
                int paid = totalFees - remain;
                string InvoiceTypeId = dt.Rows[i]["Fld_InvoiceTypeId"].ToString();
                DataTable dtInvoiceType = PFUCommonCLass.Common.GetDataTableModify(@"
SELECT * from tbl_invoicetype where fld_invoicetypeid=" + Convert.ToInt32(InvoiceTypeId));
                results.Add(new AllInvoices(Convert.ToDateTime(dt.Rows[i]["Fld_Date"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_ID"].ToString(), dtInvoiceType.Rows[0]["Fld_InvoiceType"].ToString(), totalFees.ToString(), paid.ToString(), remain.ToString(), dt.Rows[i]["Fld_RandomNumber"].ToString(), dt.Rows[i]["Fld_ContainerNumber"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllInvoices> ViewAllInvoicesById(string BuyerId, string InvoiceNum)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"
SELECT distinct Tbl_Invoices.Fld_ID,Tbl_Invoices.Fld_RandomNumber,Tbl_Invoices.Fld_Date,Tbl_Invoices.Fld_BuyerId,Tbl_Invoices.Fld_BranchId,
 Tbl_Invoices.Fld_InvoiceTypeId,Tbl_Invoices.Fld_ContainerNumber 
  FROM            Tbl_Vehicle  right outer JOIN
                          Tbl_Invoices
 on Tbl_Invoices.Fld_CarId=Tbl_Vehicle.Fld_CarId
  left outer JOIN
                          Tbl_Boxes
 on Tbl_Invoices.Fld_BoxId=Tbl_Boxes.Fld_BoxId
					where
			(Tbl_Invoices.Fld_BoxId=-1
              and Tbl_Invoices.Fld_CarId=-1 and Tbl_Invoices.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId))
               + " and  Tbl_Invoices.Fld_ID=N'" + DecryptString(InvoiceNum) + "') or ( Tbl_Vehicle.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId))
              + "and  Tbl_Invoices.Fld_ID=N'" + DecryptString(InvoiceNum) + "') or (  Tbl_Boxes.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId))
         + "  and  Tbl_Invoices.Fld_ID=N'" + DecryptString(InvoiceNum) + "') GROUP BY Tbl_Invoices.Fld_ID,Tbl_Invoices.Fld_RandomNumber,Tbl_Invoices.Fld_Date,Tbl_Invoices.Fld_BuyerId,Tbl_Invoices.Fld_InvoiceTypeId,Tbl_Invoices.Fld_ContainerNumber ,Tbl_Invoices.Fld_BranchId order by Fld_ID desc");
            List<AllInvoices> results = new List<AllInvoices>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataTable dtInv2 = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_Invoices where Fld_ID='" + dt.Rows[i]["Fld_ID"].ToString() + "'");
                int price = 0;
                int del = 0;
                int shi = 0;
                int deal = 0;
                int sto = 0;
                int load = 0;
                int late = 0;
                int ins = 0;
                int totalFees = 0;
                //  int remain = 0;
                foreach (DataRow dr in dtInv2.Rows)
                {
                    price += Convert.ToInt32(dr["Fld_PriceAfter"].ToString());
                    del += Convert.ToInt32(dr["Fld_DeliveryAfter"].ToString());
                    shi += Convert.ToInt32(dr["Fld_ShippingAfter"].ToString());
                    deal += Convert.ToInt32(dr["Fld_DealerAfter"].ToString());
                    sto += Convert.ToInt32(dr["Fld_StorageAfter"].ToString());
                    load += Convert.ToInt32(dr["Fld_LoadingAfter"].ToString());
                    late += Convert.ToInt32(dr["Fld_LateAfter"].ToString());
                    ins += Convert.ToInt32(dr["Fld_InsuranceAfter"].ToString());
                    totalFees += Convert.ToInt32(dr["Fld_TotalFees"].ToString());
                    //   remain += Convert.ToInt32(dr["Fld_Remain"].ToString());
                }
                int remain = Convert.ToInt32(dtInv2.Rows[0]["Fld_Remain"].ToString());
                int paid = totalFees - remain;
                string InvoiceTypeId = dt.Rows[i]["Fld_InvoiceTypeId"].ToString();
                DataTable dtInvoiceType = PFUCommonCLass.Common.GetDataTableModify(@"
SELECT * from tbl_invoicetype where fld_invoicetypeid=" + Convert.ToInt32(InvoiceTypeId));
                results.Add(new AllInvoices(Convert.ToDateTime(dt.Rows[i]["Fld_Date"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_ID"].ToString(), dtInvoiceType.Rows[0]["Fld_InvoiceType"].ToString(), totalFees.ToString(), paid.ToString(), remain.ToString(), dt.Rows[i]["Fld_RandomNumber"].ToString(), dt.Rows[i]["Fld_ContainerNumber"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllInvoices> CustomerViewAllInvoices(string BuyerId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"
SELECT distinct Tbl_AgentInvoices.Fld_ID,Tbl_AgentInvoices.Fld_RandomNumber,Tbl_AgentInvoices.Fld_Date,Tbl_AgentInvoices.Fld_AgentCustomer,
 Tbl_AgentInvoices.Fld_InvoiceTypeId,Tbl_AgentInvoices.Fld_ContainerNumber 
  FROM           
                          Tbl_AgentInvoices
where
Tbl_AgentInvoices.Fld_AgentCustomer=" + Convert.ToInt32(DecryptString(BuyerId)));
            List<AllInvoices> results = new List<AllInvoices>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataTable dtInv2 = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_AgentInvoices where Fld_ID='" + dt.Rows[i]["Fld_ID"].ToString() + "'");
                int totalFees = 0;
                //  int remain = 0;
                foreach (DataRow dr in dtInv2.Rows)
                {
                    totalFees += Convert.ToInt32(dr["Fld_TotalFees"].ToString());
                    //   remain += Convert.ToInt32(dr["Fld_Remain"].ToString());
                }
                int remain = Convert.ToInt32(dtInv2.Rows[0]["Fld_Remain"].ToString());
                int paid = totalFees - remain;
                string InvoiceTypeId = dt.Rows[i]["Fld_InvoiceTypeId"].ToString();
                DataTable dtInvoiceType = PFUCommonCLass.Common.GetDataTableModify(@"
SELECT * from tbl_invoicetype where fld_invoicetypeid=" + Convert.ToInt32(InvoiceTypeId));
                results.Add(new AllInvoices(Convert.ToDateTime(dt.Rows[i]["Fld_Date"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_ID"].ToString(), dtInvoiceType.Rows[0]["Fld_InvoiceType"].ToString(), totalFees.ToString(), paid.ToString(), remain.ToString(), dt.Rows[i]["Fld_RandomNumber"].ToString(), dt.Rows[i]["Fld_ContainerNumber"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
            //return json;
        }
        public List<AllInvoices> CustomerViewAllInvoicesByStatus(string BuyerId, string StatusId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"
 SELECT distinct Tbl_AgentInvoices.Fld_ID,Tbl_AgentInvoices.Fld_RandomNumber,Tbl_AgentInvoices.Fld_Date,Tbl_AgentInvoices.Fld_AgentCustomer,
 Tbl_AgentInvoices.Fld_InvoiceTypeId,Tbl_AgentInvoices.Fld_ContainerNumber 
  FROM           
                          Tbl_AgentInvoices
where
Tbl_AgentInvoices.Fld_AgentCustomer=" + Convert.ToInt32(DecryptString(BuyerId))
         + "  and Tbl_AgentInvoices.Fld_InvoiceTypeId=" + Convert.ToInt32(DecryptString(StatusId)));
            List<AllInvoices> results = new List<AllInvoices>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataTable dtInv2 = PFUCommonCLass.Common.GetDataTableModify("select *  from    Tbl_AgentInvoices  where Fld_ID='" + dt.Rows[i]["Fld_ID"].ToString() + "'");
                int totalFees = 0;
                //  int remain = 0;
                foreach (DataRow dr in dtInv2.Rows)
                {
                    totalFees += Convert.ToInt32(dr["Fld_TotalFees"].ToString());
                    //   remain += Convert.ToInt32(dr["Fld_Remain"].ToString());
                }
                int remain = Convert.ToInt32(dtInv2.Rows[0]["Fld_Remain"].ToString());
                int paid = totalFees - remain;
                string InvoiceTypeId = dt.Rows[i]["Fld_InvoiceTypeId"].ToString();
                DataTable dtInvoiceType = PFUCommonCLass.Common.GetDataTableModify(@"
SELECT * from tbl_invoicetype where fld_invoicetypeid=" + Convert.ToInt32(InvoiceTypeId));
                results.Add(new AllInvoices(Convert.ToDateTime(dt.Rows[i]["Fld_Date"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_ID"].ToString(), dtInvoiceType.Rows[0]["Fld_InvoiceType"].ToString(), totalFees.ToString(), paid.ToString(), remain.ToString(), dt.Rows[i]["Fld_RandomNumber"].ToString(), dt.Rows[i]["Fld_ContainerNumber"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllInvoices> CustomerViewAllInvoicesById(string BuyerId, string InvoiceNum)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"
SELECT distinct Tbl_AgentInvoices.Fld_ID,Tbl_AgentInvoices.Fld_RandomNumber,Tbl_AgentInvoices.Fld_Date,Tbl_AgentInvoices.Fld_AgentCustomer,
 Tbl_AgentInvoices.Fld_InvoiceTypeId,Tbl_AgentInvoices.Fld_ContainerNumber 
  FROM           
                          Tbl_AgentInvoices
 where
 Tbl_AgentInvoices.Fld_AgentCustomer=" + Convert.ToInt32(DecryptString(BuyerId))
           + "  and  Tbl_AgentInvoices.Fld_ID=N'" + DecryptString(InvoiceNum) + "' ");
            List<AllInvoices> results = new List<AllInvoices>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataTable dtInv2 = PFUCommonCLass.Common.GetDataTableModify("select *  from   Tbl_AgentInvoices where Fld_ID='" + dt.Rows[i]["Fld_ID"].ToString() + "'");
                int totalFees = 0;
                //  int remain = 0;
                foreach (DataRow dr in dtInv2.Rows)
                {
                    totalFees += Convert.ToInt32(dr["Fld_TotalFees"].ToString());
                    //   remain += Convert.ToInt32(dr["Fld_Remain"].ToString());
                }
                int remain = Convert.ToInt32(dtInv2.Rows[0]["Fld_Remain"].ToString());
                int paid = totalFees - remain;
                string InvoiceTypeId = dt.Rows[i]["Fld_InvoiceTypeId"].ToString();
                DataTable dtInvoiceType = PFUCommonCLass.Common.GetDataTableModify(@"
SELECT * from tbl_invoicetype where fld_invoicetypeid=" + Convert.ToInt32(InvoiceTypeId));
                results.Add(new AllInvoices(Convert.ToDateTime(dt.Rows[i]["Fld_Date"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_ID"].ToString(), dtInvoiceType.Rows[0]["Fld_InvoiceType"].ToString(), totalFees.ToString(), paid.ToString(), remain.ToString(), dt.Rows[i]["Fld_RandomNumber"].ToString(), dt.Rows[i]["Fld_ContainerNumber"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public OneInvoice ViewOneInvoice(string RandomNumber)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_Invoices where Fld_RandomNumber='" + RandomNumber + "'");
            int price = 0;
            int del = 0;
            int shi = 0;
            int deal = 0;
            int sto = 0;
            int load = 0;
            int late = 0;
            int ins = 0;
            int totalFees = 0;
            //  int remain = 0;
            foreach (DataRow dr in dt.Rows)
            {
                price += Convert.ToInt32(dr["Fld_PriceAfter"].ToString());
                del += Convert.ToInt32(dr["Fld_DeliveryAfter"].ToString());
                shi += Convert.ToInt32(dr["Fld_ShippingAfter"].ToString());
                deal += Convert.ToInt32(dr["Fld_DealerAfter"].ToString());
                sto += Convert.ToInt32(dr["Fld_StorageAfter"].ToString());
                load += Convert.ToInt32(dr["Fld_LoadingAfter"].ToString());
                late += Convert.ToInt32(dr["Fld_LateAfter"].ToString());
                ins += Convert.ToInt32(dr["Fld_InsuranceAfter"].ToString());
                totalFees += Convert.ToInt32(dr["Fld_TotalFees"].ToString());
                //   remain += Convert.ToInt32(dr["Fld_Remain"].ToString());
            }
            int remain = Convert.ToInt32(dt.Rows[0]["Fld_Remain"].ToString());
            int paid = totalFees - remain;
            OneInvoice results = new OneInvoice(Convert.ToDateTime(dt.Rows[0]["Fld_Date"].ToString()).ToShortDateString(), dt.Rows[0]["Fld_ID"].ToString(), dt.Rows[0]["Fld_Description"].ToString(), totalFees.ToString(), paid.ToString(), remain.ToString());
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public OneInvoice CustomerViewOneInvoice(string RandomNumber)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_AgentInvoices where Fld_RandomNumber='" + RandomNumber + "'");
            int totalFees = 0;
            //  int remain = 0;
            foreach (DataRow dr in dt.Rows)
            {
                totalFees += Convert.ToInt32(dr["Fld_TotalFees"].ToString());
                //   remain += Convert.ToInt32(dr["Fld_Remain"].ToString());
            }
            int remain = Convert.ToInt32(dt.Rows[0]["Fld_Remain"].ToString());
            int paid = totalFees - remain;
            OneInvoice results = new OneInvoice(Convert.ToDateTime(dt.Rows[0]["Fld_Date"].ToString()).ToShortDateString(), dt.Rows[0]["Fld_ID"].ToString(), dt.Rows[0]["Fld_Description"].ToString(), totalFees.ToString(), paid.ToString(), remain.ToString());
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public OneContainer ViewOneInvoiceContainer(string RandomNumber)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_Invoices where Fld_RandomNumber='" + RandomNumber + "'");
            if (dt.Rows[0]["Fld_ContainerNumber"].ToString() != "0")
            {
                DataTable dtCon = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_Container where Fld_ContainerNumber='" + dt.Rows[0]["Fld_ContainerNumber"].ToString() + "'");
                string conNum = dtCon.Rows[0]["Fld_ContainerNumber"].ToString();
                string BookNum = dtCon.Rows[0]["Fld_BookingNumber"].ToString();
                string Departure = Convert.ToDateTime(dtCon.Rows[0]["Fld_DepartureDate"].ToString()).ToShortDateString();
                string Arrival = Convert.ToDateTime(dtCon.Rows[0]["Fld_ArrivalDate"].ToString()).ToShortDateString();
                string Weight;
                if (string.IsNullOrEmpty(dtCon.Rows[0]["Fld_WeightId"].ToString()) || dtCon.Rows[0]["Fld_WeightId"].ToString() == "-1")
                {
                    Weight = "";
                }
                else
                {
                    DataTable dtWeight = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_Weight where Fld_WeightId=" + Convert.ToInt32(dtCon.Rows[0]["Fld_WeightId"].ToString()));
                    Weight = dtWeight.Rows[0]["Fld_WeightName"].ToString();
                }
                DataTable dtLoading = PFUCommonCLass.Common.GetDataTableModify(@"Select * From Tbl_LoadingPort where Fld_LoadingPortId=" + Convert.ToInt32(dtCon.Rows[0]["Fld_LoadingPortId"].ToString()));
                string Load = dtLoading.Rows[0]["Fld_LoadingPortName"].ToString();
                DataTable dtLine = PFUCommonCLass.Common.GetDataTableModify(@"Select * From Tbl_ShippingLines where Fld_LineId=" + Convert.ToInt32(dtCon.Rows[0]["Fld_LineId"].ToString()));
                string Line = dtLine.Rows[0]["Fld_LineName"].ToString();
                DataTable dtDes = PFUCommonCLass.Common.GetDataTableModify(@"Select * From Tbl_Destination where Fld_DestinationId=" + Convert.ToInt32(dtCon.Rows[0]["Fld_DestinationId"].ToString()));
                string Dest = dtDes.Rows[0]["Fld_DestinationName"].ToString();
                OneContainer results = new OneContainer(conNum, BookNum, Load, Dest, Departure, Arrival, "", Line, "", "", "", "");
                return results;
            }
            else
            {
                OneContainer results = new OneContainer("", "", "", "", "", "", "", "", "", "", "", "");
                return results;
            }
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public OneContainer CustomerViewOneInvoiceContainer(string RandomNumber)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_agentInvoices where Fld_RandomNumber='" + RandomNumber + "'");
            if (dt.Rows[0]["Fld_ContainerNumber"].ToString() != "0")
            {
                DataTable dtCon = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_Container where Fld_ContainerNumber='" + dt.Rows[0]["Fld_ContainerNumber"].ToString() + "'");
                string conNum = dtCon.Rows[0]["Fld_ContainerNumber"].ToString();
                string BookNum = dtCon.Rows[0]["Fld_BookingNumber"].ToString();
                string Departure = Convert.ToDateTime(dtCon.Rows[0]["Fld_DepartureDate"].ToString()).ToShortDateString();
                string Arrival = Convert.ToDateTime(dtCon.Rows[0]["Fld_ArrivalDate"].ToString()).ToShortDateString();
                string Weight;
                if (string.IsNullOrEmpty(dtCon.Rows[0]["Fld_WeightId"].ToString()) || dtCon.Rows[0]["Fld_WeightId"].ToString() == "-1")
                {
                    Weight = "";
                }
                else
                {
                    DataTable dtWeight = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_Weight where Fld_WeightId=" + Convert.ToInt32(dtCon.Rows[0]["Fld_WeightId"].ToString()));
                    Weight = dtWeight.Rows[0]["Fld_WeightName"].ToString();
                }
                DataTable dtLoading = PFUCommonCLass.Common.GetDataTableModify(@"Select * From Tbl_LoadingPort where Fld_LoadingPortId=" + Convert.ToInt32(dtCon.Rows[0]["Fld_LoadingPortId"].ToString()));
                string Load = dtLoading.Rows[0]["Fld_LoadingPortName"].ToString();
                DataTable dtLine = PFUCommonCLass.Common.GetDataTableModify(@"Select * From Tbl_ShippingLines where Fld_LineId=" + Convert.ToInt32(dtCon.Rows[0]["Fld_LineId"].ToString()));
                string Line = dtLine.Rows[0]["Fld_LineName"].ToString();
                DataTable dtDes = PFUCommonCLass.Common.GetDataTableModify(@"Select * From Tbl_Destination where Fld_DestinationId=" + Convert.ToInt32(dtCon.Rows[0]["Fld_DestinationId"].ToString()));
                string Dest = dtDes.Rows[0]["Fld_DestinationName"].ToString();
                OneContainer results = new OneContainer(conNum, BookNum, Load, Dest, Departure, Arrival, "", Line, "", "", "", "");
                return results;
            }
            else
            {
                OneContainer results = new OneContainer("", "", "", "", "", "", "", "", "", "", "", "");
                return results;
            }
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<OneInvoiceCar> ViewOneInvoiceCar(string RandomNumber)
        {
            List<OneInvoiceCar> results = new List<OneInvoiceCar>();
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_Invoices where Fld_RandomNumber='" + RandomNumber + "'");
            string Des = "";
            string Auction = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[0]["Fld_ContainerNumber"].ToString() != "0")
                {
                    DataTable dtCar = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_Vehicle where Fld_CarId=" + Convert.ToInt32(dt.Rows[i]["Fld_CarId"].ToString()));
                    string vin = dtCar.Rows[0]["Fld_Vin"].ToString();
                    DataTable dtYear = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_Year where Fld_YearId=" + Convert.ToInt32(dtCar.Rows[0]["Fld_YearId"].ToString()));
                    DataTable dtCat = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_Category where Fld_CatId=" + Convert.ToInt32(dtCar.Rows[0]["Fld_CatId"].ToString()));
                    string cat = dtCat.Rows[0]["Fld_CatName"].ToString();
                    string year = dtYear.Rows[0]["Fld_Year"].ToString();
                    Des = cat + " " + year;
                    string AucId = dtCar.Rows[0]["Fld_AuctionId"].ToString();
                    DataTable dtAuc = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_Auction where Fld_AuctionId=" + Convert.ToInt32(AucId));
                    Auction = dtAuc.Rows[0]["Fld_AuctionName"].ToString();
                }
                else
                {
                    Des = dt.Rows[0]["Fld_VinDetails"].ToString();
                }
                string Price = dt.Rows[i]["Fld_PriceAfter"].ToString();
                string Delivery = dt.Rows[i]["Fld_DeliveryAfter"].ToString();
                string Shipping = dt.Rows[i]["Fld_ShippingAfter"].ToString();
                String Dealer = dt.Rows[i]["Fld_DealerAfter"].ToString();
                String Storage = dt.Rows[i]["Fld_StorageAfter"].ToString();
                String Title = dt.Rows[i]["Fld_LoadingAfter"].ToString();
                String Other = dt.Rows[i]["Fld_LateAfter"].ToString();
                String OffSite = dt.Rows[i]["Fld_InsuranceAfter"].ToString();
                String Total = dt.Rows[i]["Fld_TotalFees"].ToString();
                results.Add(new OneInvoiceCar(Des, Auction, Price, Delivery, Shipping, Dealer, Storage, Title, Other, OffSite, Total));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<CustomerOneInvoiceCar> CustomerViewOneInvoiceCar(string RandomNumber)
        {
            List<CustomerOneInvoiceCar> results = new List<CustomerOneInvoiceCar>();
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_agentInvoices where Fld_RandomNumber='" + RandomNumber + "'");
            string Des = "";
            string Auction = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[0]["Fld_ContainerNumber"].ToString() != "0")
                {
                    DataTable dtCar = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_Vehicle where Fld_CarId=" + Convert.ToInt32(dt.Rows[i]["Fld_CarId"].ToString()));
                    string vin = dtCar.Rows[0]["Fld_Vin"].ToString();
                    DataTable dtYear = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_Year where Fld_YearId=" + Convert.ToInt32(dtCar.Rows[0]["Fld_YearId"].ToString()));
                    DataTable dtCat = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_Category where Fld_CatId=" + Convert.ToInt32(dtCar.Rows[0]["Fld_CatId"].ToString()));
                    string cat = dtCat.Rows[0]["Fld_CatName"].ToString();
                    string year = dtYear.Rows[0]["Fld_Year"].ToString();
                    Des = cat + " " + year;
                    string AucId = dtCar.Rows[0]["Fld_AuctionId"].ToString();
                    DataTable dtAuc = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_Auction where Fld_AuctionId=" + Convert.ToInt32(AucId));
                    Auction = dtAuc.Rows[0]["Fld_AuctionName"].ToString();
                }
                else
                {
                    Des = dt.Rows[0]["Fld_VinDetails"].ToString();
                }
                string Price = dt.Rows[i]["Fld_PriceAfter"].ToString();
                string Delivery = dt.Rows[i]["Fld_DeliveryAfter"].ToString();
                string Shipping = dt.Rows[i]["Fld_ShippingAfter"].ToString();
                String Dealer = dt.Rows[i]["Fld_DealerAfter"].ToString();
                String Storage = dt.Rows[i]["Fld_StorageAfter"].ToString();
                String Title = dt.Rows[i]["Fld_TitleAfter"].ToString();
                String OffSite = dt.Rows[i]["Fld_OtherAfter"].ToString();
                String Total = dt.Rows[i]["Fld_TotalFees"].ToString();
                String Export = dt.Rows[i]["Fld_ExportAfter"].ToString();
                string Clearance = dt.Rows[i]["Fld_ClearanceAfter"].ToString();
                string Custom = dt.Rows[i]["Fld_CustomTaxAfter"].ToString();
                string StorageWarehouse = dt.Rows[i]["Fld_StorageWarehouseAfter"].ToString();
                results.Add(new CustomerOneInvoiceCar(Des, Auction, Price, Delivery, Shipping, Dealer, Storage, Title, Export, Custom, Clearance, OffSite, StorageWarehouse, Total));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<CarPictures> ViewOneCarPictures(string CarId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT Tbl_Gallery.*
FROM            Tbl_Gallery
                         WHERE Tbl_Gallery.Fld_CarId=" + Convert.ToInt32(DecryptString(CarId)));
            string ImagePath;
            List<CarPictures> results = new List<CarPictures>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/Gallery/" + dt.Rows[i]["Fld_Pic"].ToString();
                results.Add(new CarPictures(dt.Rows[i]["Fld_PicId"].ToString(), ImagePath));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<CarDocuments> ViewOneCarFiles(string CarId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@" select * from Tbl_CarDocs 
                         WHERE Tbl_CarDocs.Fld_CarId=" + Convert.ToInt32(DecryptString(CarId)));
            string ImagePath;
            List<CarDocuments> results = new List<CarDocuments>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/CarDocument/" + dt.Rows[i]["Fld_File"].ToString();
                results.Add(new CarDocuments(dt.Rows[i]["Fld_FileId"].ToString(), dt.Rows[i]["Fld_FileName"].ToString(), ImagePath));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public OneContainer ViewOneContainer(string ContainerNum)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"
SELECT distinct 
       Tbl_Container.[Fld_LoadingPortId]
      , Tbl_Container.[Fld_DestinationId]
      , Tbl_Container.[Fld_ContainerNumber]
      , Tbl_Container.[Fld_LineId]
      , Tbl_Container.[Fld_BookingNumber]
      , Tbl_Container.[Fld_DepartureDate]
      , Tbl_Container.[Fld_ArrivalDate]
   , Tbl_Container.[Fld_CutOff]
      , Tbl_Container.[Fld_BranchId],
Tbl_Container.[Fld_ContainerStatusId],
Tbl_Container.[Fld_TerminalId],
Tbl_Container.[Fld_BLCopy],
Tbl_Container.[Fld_DockReceipt],
Tbl_Container.[Fld_TelexRelease],
Tbl_Container.[Fld_WeightId],
Tbl_LoadingPort.*, 
Tbl_Destination.*,
 Tbl_ShippingLines.*
,Tbl_Branch.*,Tbl_ContainerStatus.*,Tbl_Weight.*
FROM            Tbl_Container INNER JOIN
                         Tbl_LoadingPort ON Tbl_Container.Fld_LoadingPortId = Tbl_LoadingPort.Fld_LoadingPortId INNER JOIN
                         Tbl_Destination ON Tbl_Container.Fld_DestinationId = Tbl_Destination.Fld_DestinationId INNER JOIN
                         Tbl_ShippingLines ON Tbl_Container.Fld_LineId = Tbl_ShippingLines.Fld_LineId
INNER JOIN
 Tbl_Branch ON Tbl_Container.Fld_BranchId = Tbl_Branch.Fld_BranchId
INNER JOIN
 Tbl_ContainerStatus ON Tbl_Container.Fld_ContainerStatusId = Tbl_ContainerStatus.Fld_ContainerStatusId
INNER JOIN
 Tbl_Weight ON Tbl_Container.Fld_WeightId = Tbl_Weight.Fld_WeightId
where Tbl_Container.Fld_ContainerNumber='" + DecryptString(ContainerNum) + "'     ORDER BY Tbl_Container.[Fld_ContainerNumber] DESC");
            string telex;
            if (Convert.ToBoolean(dt.Rows[0]["Fld_TelexRelease"].ToString()) == false)
            {
                telex = "No";
            }
            else
            {
                telex = "Yes";
            }
            string blCopy = "";
            string dock = "";
            if (dt.Rows[0]["Fld_BLCopy"].ToString() != "")
            {
                blCopy = "https://veroshipping.com/Upload/ContainerDocument/" + dt.Rows[0]["Fld_BLCopy"].ToString();
            }
            if (dt.Rows[0]["Fld_DockReceipt"].ToString() != "")
            {
                dock = "https://veroshipping.com/Upload/ContainerDocument/" + dt.Rows[0]["Fld_DockReceipt"].ToString();
            }
            OneContainer results = new OneContainer(dt.Rows[0]["Fld_ContainerNumber"].ToString(), dt.Rows[0]["Fld_BookingNumber"].ToString(), dt.Rows[0]["Fld_LoadingPortName"].ToString(), dt.Rows[0]["Fld_DestinationName"].ToString(), Convert.ToDateTime(dt.Rows[0]["Fld_DepartureDate"].ToString()).ToShortDateString(), Convert.ToDateTime(dt.Rows[0]["Fld_ArrivalDate"].ToString()).ToShortDateString(), Convert.ToDateTime(dt.Rows[0]["Fld_CutOFF"].ToString()).ToShortDateString(), dt.Rows[0]["Fld_LineName"].ToString(), dt.Rows[0]["Fld_ContainerStatus"].ToString(), telex, blCopy, dock);
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllContainers> ViewAllContainers(string BuyerId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"exec GetContinerIndexed 1," + Convert.ToInt32(DecryptString(BuyerId)) + ",0");
            List<AllContainers> results = new List<AllContainers>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                results.Add(new AllContainers(dt.Rows[i]["Fld_BookingNumber"].ToString(), dt.Rows[i]["Fld_ContainerNumber"].ToString(), dt.Rows[i]["Fld_LoadingPortName"].ToString(), dt.Rows[i]["Fld_DestinationName"].ToString(), Convert.ToDateTime(dt.Rows[i]["Fld_DepartureDate"].ToString()).ToShortDateString(), Convert.ToDateTime(dt.Rows[i]["Fld_ArrivalDate"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_ContainerStatus"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllContainers> ViewAllContainersByStatus(string BuyerId, string StatusId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"exec  GetContinerIndexedByStatusId 1," + Convert.ToInt32(DecryptString(BuyerId)) + ",0," + Convert.ToInt32(DecryptString(StatusId)));
            List<AllContainers> results = new List<AllContainers>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                results.Add(new AllContainers(dt.Rows[i]["Fld_BookingNumber"].ToString(), dt.Rows[i]["Fld_ContainerNumber"].ToString(), dt.Rows[i]["Fld_LoadingPortName"].ToString(), dt.Rows[i]["Fld_DestinationName"].ToString(), Convert.ToDateTime(dt.Rows[i]["Fld_DepartureDate"]).ToShortDateString(), Convert.ToDateTime(dt.Rows[i]["Fld_ArrivalDate"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_ContainerStatus"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllContainers> ViewAllContainersByLoadingPort(string BuyerId, string LoadingPortId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"exec  GetContinerIndexedByLoadingPortId 1," + Convert.ToInt32(DecryptString(BuyerId)) + ",0," + Convert.ToInt32(DecryptString(LoadingPortId)));
            List<AllContainers> results = new List<AllContainers>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                results.Add(new AllContainers(dt.Rows[i]["Fld_BookingNumber"].ToString(), dt.Rows[i]["Fld_ContainerNumber"].ToString(), dt.Rows[i]["Fld_LoadingPortName"].ToString(), dt.Rows[i]["Fld_DestinationName"].ToString(), Convert.ToDateTime(dt.Rows[i]["Fld_DepartureDate"].ToString()).ToShortDateString(), Convert.ToDateTime(dt.Rows[i]["Fld_ArrivalDate"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_ContainerStatus"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllCars> ViewAllCarsByStatus(string BuyerId, string CarStatusId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT    top(50)    Tbl_Vehicle.Fld_CarId, Tbl_Vehicle.Fld_Color, Tbl_Vehicle.Fld_Engine, Tbl_Vehicle.Fld_VIN, Tbl_Vehicle.Fld_Lot
, Tbl_Vehicle.Fld_AuctionId, Tbl_Vehicle.Fld_CarStatusId, Tbl_Vehicle.Fld_CatId, 
                         Tbl_Vehicle.Fld_CityId, Tbl_Vehicle.Fld_DestinationId, Tbl_Vehicle.Fld_LoadingPortId, Tbl_Vehicle.Fld_PrivacyId, Tbl_Vehicle.Fld_TitleStatusId, Tbl_Vehicle.Fld_YearId, Tbl_Vehicle.Fld_BuyerId, Tbl_Vehicle.Fld_BranchId, 
                         Tbl_Vehicle.Fld_KeyNumber, Tbl_Vehicle.Fld_Pic,Tbl_Vehicle.Fld_PurchaseDate,Tbl_Vehicle.FromDispatch,Tbl_Vehicle.Fld_ContainerNumber,Tbl_Vehicle.Fld_ColorId,
Tbl_Year.Fld_YearId AS Expr1, Tbl_Year.Fld_Year, Tbl_LoadingPort.Fld_LoadingPortId AS Expr3, 
                         Tbl_LoadingPort.Fld_LoadingPortName, Tbl_Destination.Fld_DestinationId AS Expr4, Tbl_Destination.Fld_DestinationName, Tbl_CarStatus.Fld_CarStatusId AS Expr5, Tbl_CarStatus.Fld_CarStatus, 
                         Tbl_Category.Fld_CatId AS Expr6, Tbl_Category.Fld_CatName, Tbl_Buyer.Fld_BuyerId AS Expr7, Tbl_Buyer.Fld_Name, Tbl_City.Fld_CityId AS Expr8, Tbl_City.Fld_CityName,
Tbl_TitleStatus.Fld_TitleStatus
FROM            Tbl_Vehicle INNER JOIN
                         Tbl_Year ON Tbl_Vehicle.Fld_YearId = Tbl_Year.Fld_YearId INNER JOIN
                         Tbl_LoadingPort ON Tbl_Vehicle.Fld_LoadingPortId = Tbl_LoadingPort.Fld_LoadingPortId INNER JOIN
                         Tbl_Destination ON Tbl_Vehicle.Fld_DestinationId = Tbl_Destination.Fld_DestinationId INNER JOIN
                         Tbl_Category ON Tbl_Vehicle.Fld_CatId = Tbl_Category.Fld_CatId INNER JOIN
                         Tbl_CarStatus ON Tbl_Vehicle.Fld_CarStatusId = Tbl_CarStatus.Fld_CarStatusId INNER JOIN
                         Tbl_Buyer ON Tbl_Vehicle.Fld_BuyerId = Tbl_Buyer.Fld_BuyerId INNER JOIN
                         Tbl_City ON Tbl_Vehicle.Fld_CityId = Tbl_City.Fld_CityId INNER JOIN
  Tbl_TitleStatus ON Tbl_Vehicle.Fld_TitleStatusId = Tbl_TitleStatus.Fld_TitleStatusId
						 Where  Tbl_Vehicle.Fld_BuyerId =" + Convert.ToInt32(DecryptString(BuyerId)) + " and Tbl_Vehicle.Fld_CarStatusId=" + Convert.ToInt32(DecryptString(CarStatusId)) + " order by  Tbl_Vehicle.Fld_CarId desc");
            string ImagePath;
            string type;
            List<AllCars> results = new List<AllCars>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/Vehicle/" + dt.Rows[i]["Fld_Pic"].ToString();
                type = dt.Rows[i]["Fld_Year"].ToString() + dt.Rows[i]["Fld_CatName"].ToString();
                results.Add(new AllCars(dt.Rows[i]["Fld_CarId"].ToString(), type, dt.Rows[i]["Fld_Vin"].ToString(), dt.Rows[i]["Fld_Lot"].ToString(), Convert.ToDateTime(dt.Rows[i]["FromDispatch"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_CityName"].ToString(), dt.Rows[i]["Fld_LoadingPortName"].ToString(), dt.Rows[i]["Fld_TitleStatus"].ToString(), dt.Rows[i]["Fld_CarStatus"].ToString(), ImagePath));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllCars> ViewAllCarsByLoadingPort(string BuyerId, string LoadingPortId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT    top(50)    Tbl_Vehicle.Fld_CarId, Tbl_Vehicle.Fld_Color, Tbl_Vehicle.Fld_Engine, Tbl_Vehicle.Fld_VIN, Tbl_Vehicle.Fld_Lot
, Tbl_Vehicle.Fld_AuctionId, Tbl_Vehicle.Fld_CarStatusId, Tbl_Vehicle.Fld_CatId, 
                         Tbl_Vehicle.Fld_CityId, Tbl_Vehicle.Fld_DestinationId, Tbl_Vehicle.Fld_LoadingPortId, Tbl_Vehicle.Fld_PrivacyId, Tbl_Vehicle.Fld_TitleStatusId, Tbl_Vehicle.Fld_YearId, Tbl_Vehicle.Fld_BuyerId, Tbl_Vehicle.Fld_BranchId, 
                         Tbl_Vehicle.Fld_KeyNumber, Tbl_Vehicle.Fld_Pic,Tbl_Vehicle.Fld_PurchaseDate,Tbl_Vehicle.FromDispatch,Tbl_Vehicle.Fld_ContainerNumber,Tbl_Vehicle.Fld_ColorId,
Tbl_Year.Fld_YearId AS Expr1, Tbl_Year.Fld_Year, Tbl_LoadingPort.Fld_LoadingPortId AS Expr3, 
                         Tbl_LoadingPort.Fld_LoadingPortName, Tbl_Destination.Fld_DestinationId AS Expr4, Tbl_Destination.Fld_DestinationName, Tbl_CarStatus.Fld_CarStatusId AS Expr5, Tbl_CarStatus.Fld_CarStatus, 
                         Tbl_Category.Fld_CatId AS Expr6, Tbl_Category.Fld_CatName, Tbl_Buyer.Fld_BuyerId AS Expr7, Tbl_Buyer.Fld_Name, Tbl_City.Fld_CityId AS Expr8, Tbl_City.Fld_CityName,
Tbl_TitleStatus.Fld_TitleStatus
FROM            Tbl_Vehicle INNER JOIN
                         Tbl_Year ON Tbl_Vehicle.Fld_YearId = Tbl_Year.Fld_YearId INNER JOIN
                         Tbl_LoadingPort ON Tbl_Vehicle.Fld_LoadingPortId = Tbl_LoadingPort.Fld_LoadingPortId INNER JOIN
                         Tbl_Destination ON Tbl_Vehicle.Fld_DestinationId = Tbl_Destination.Fld_DestinationId INNER JOIN
                         Tbl_Category ON Tbl_Vehicle.Fld_CatId = Tbl_Category.Fld_CatId INNER JOIN
                         Tbl_CarStatus ON Tbl_Vehicle.Fld_CarStatusId = Tbl_CarStatus.Fld_CarStatusId INNER JOIN
                         Tbl_Buyer ON Tbl_Vehicle.Fld_BuyerId = Tbl_Buyer.Fld_BuyerId INNER JOIN
                         Tbl_City ON Tbl_Vehicle.Fld_CityId = Tbl_City.Fld_CityId INNER JOIN
  Tbl_TitleStatus ON Tbl_Vehicle.Fld_TitleStatusId = Tbl_TitleStatus.Fld_TitleStatusId
						 Where  Tbl_Vehicle.Fld_BuyerId =" + Convert.ToInt32(DecryptString(BuyerId)) + " and  Tbl_Vehicle.Fld_LoadingPortId=" + Convert.ToInt32(DecryptString(LoadingPortId)) + " order by  Tbl_Vehicle.Fld_CarId desc");
            string ImagePath;
            string type;
            List<AllCars> results = new List<AllCars>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/Vehicle/" + dt.Rows[i]["Fld_Pic"].ToString();
                type = dt.Rows[i]["Fld_Year"].ToString() + dt.Rows[i]["Fld_CatName"].ToString();
                results.Add(new AllCars(dt.Rows[i]["Fld_CarId"].ToString(), type, dt.Rows[i]["Fld_Vin"].ToString(), dt.Rows[i]["Fld_Lot"].ToString(), Convert.ToDateTime(dt.Rows[i]["FromDispatch"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_CityName"].ToString(), dt.Rows[i]["Fld_LoadingPortName"].ToString(), dt.Rows[i]["Fld_TitleStatus"].ToString(), dt.Rows[i]["Fld_CarStatus"].ToString(), ImagePath));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllCars> CustomerViewAllCarsByStatus(string BuyerId, string CarStatusId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT    top(50)    Tbl_Vehicle.Fld_CarId, Tbl_Vehicle.Fld_Color, Tbl_Vehicle.Fld_Engine, Tbl_Vehicle.Fld_VIN, Tbl_Vehicle.Fld_Lot
, Tbl_Vehicle.Fld_AuctionId, Tbl_Vehicle.Fld_CarStatusId, Tbl_Vehicle.Fld_CatId, 
                         Tbl_Vehicle.Fld_CityId, Tbl_Vehicle.Fld_DestinationId, Tbl_Vehicle.Fld_LoadingPortId, Tbl_Vehicle.Fld_PrivacyId, Tbl_Vehicle.Fld_TitleStatusId, Tbl_Vehicle.Fld_YearId, Tbl_Vehicle.Fld_BuyerId, Tbl_Vehicle.Fld_BranchId, 
                         Tbl_Vehicle.Fld_KeyNumber, Tbl_Vehicle.Fld_Pic,Tbl_Vehicle.Fld_PurchaseDate,Tbl_Vehicle.FromDispatch,Tbl_Vehicle.Fld_ContainerNumber,Tbl_Vehicle.Fld_ColorId,
Tbl_Year.Fld_YearId AS Expr1, Tbl_Year.Fld_Year, Tbl_LoadingPort.Fld_LoadingPortId AS Expr3, 
                         Tbl_LoadingPort.Fld_LoadingPortName, Tbl_Destination.Fld_DestinationId AS Expr4, Tbl_Destination.Fld_DestinationName, Tbl_CarStatus.Fld_CarStatusId AS Expr5, Tbl_CarStatus.Fld_CarStatus, 
                         Tbl_Category.Fld_CatId AS Expr6, Tbl_Category.Fld_CatName, Tbl_Buyer.Fld_BuyerId AS Expr7, Tbl_Buyer.Fld_Name, Tbl_City.Fld_CityId AS Expr8, Tbl_City.Fld_CityName,
Tbl_TitleStatus.Fld_TitleStatus
FROM            Tbl_Vehicle INNER JOIN
                         Tbl_Year ON Tbl_Vehicle.Fld_YearId = Tbl_Year.Fld_YearId INNER JOIN
                         Tbl_LoadingPort ON Tbl_Vehicle.Fld_LoadingPortId = Tbl_LoadingPort.Fld_LoadingPortId INNER JOIN
                         Tbl_Destination ON Tbl_Vehicle.Fld_DestinationId = Tbl_Destination.Fld_DestinationId INNER JOIN
                         Tbl_Category ON Tbl_Vehicle.Fld_CatId = Tbl_Category.Fld_CatId INNER JOIN
                         Tbl_CarStatus ON Tbl_Vehicle.Fld_CarStatusId = Tbl_CarStatus.Fld_CarStatusId INNER JOIN
                         Tbl_Buyer ON Tbl_Vehicle.Fld_BuyerId = Tbl_Buyer.Fld_BuyerId INNER JOIN
                         Tbl_City ON Tbl_Vehicle.Fld_CityId = Tbl_City.Fld_CityId INNER JOIN
  Tbl_TitleStatus ON Tbl_Vehicle.Fld_TitleStatusId = Tbl_TitleStatus.Fld_TitleStatusId
						 Where  Tbl_Vehicle.Fld_AgentCustomer =" + Convert.ToInt32(DecryptString(BuyerId)) + " and Tbl_Vehicle.Fld_CarStatusId=" + Convert.ToInt32(DecryptString(CarStatusId)) + " order by  Tbl_Vehicle.Fld_CarId desc");
            string ImagePath;
            string type;
            List<AllCars> results = new List<AllCars>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/Vehicle/" + dt.Rows[i]["Fld_Pic"].ToString();
                type = dt.Rows[i]["Fld_Year"].ToString() + dt.Rows[i]["Fld_CatName"].ToString();
                results.Add(new AllCars(dt.Rows[i]["Fld_CarId"].ToString(), type, dt.Rows[i]["Fld_Vin"].ToString(), dt.Rows[i]["Fld_Lot"].ToString(), Convert.ToDateTime(dt.Rows[i]["FromDispatch"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_CityName"].ToString(), dt.Rows[i]["Fld_LoadingPortName"].ToString(), dt.Rows[i]["Fld_TitleStatus"].ToString(), dt.Rows[i]["Fld_CarStatus"].ToString(), ImagePath));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllCars> CustomerViewAllCarsByLoadingPort(string BuyerId, string LoadingPortId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT    top(50)    Tbl_Vehicle.Fld_CarId, Tbl_Vehicle.Fld_Color, Tbl_Vehicle.Fld_Engine, Tbl_Vehicle.Fld_VIN, Tbl_Vehicle.Fld_Lot
, Tbl_Vehicle.Fld_AuctionId, Tbl_Vehicle.Fld_CarStatusId, Tbl_Vehicle.Fld_CatId, 
                         Tbl_Vehicle.Fld_CityId, Tbl_Vehicle.Fld_DestinationId, Tbl_Vehicle.Fld_LoadingPortId, Tbl_Vehicle.Fld_PrivacyId, Tbl_Vehicle.Fld_TitleStatusId, Tbl_Vehicle.Fld_YearId, Tbl_Vehicle.Fld_BuyerId, Tbl_Vehicle.Fld_BranchId, 
                         Tbl_Vehicle.Fld_KeyNumber, Tbl_Vehicle.Fld_Pic,Tbl_Vehicle.Fld_PurchaseDate,Tbl_Vehicle.FromDispatch,Tbl_Vehicle.Fld_ContainerNumber,Tbl_Vehicle.Fld_ColorId,
Tbl_Year.Fld_YearId AS Expr1, Tbl_Year.Fld_Year, Tbl_LoadingPort.Fld_LoadingPortId AS Expr3, 
                         Tbl_LoadingPort.Fld_LoadingPortName, Tbl_Destination.Fld_DestinationId AS Expr4, Tbl_Destination.Fld_DestinationName, Tbl_CarStatus.Fld_CarStatusId AS Expr5, Tbl_CarStatus.Fld_CarStatus, 
                         Tbl_Category.Fld_CatId AS Expr6, Tbl_Category.Fld_CatName, Tbl_Buyer.Fld_BuyerId AS Expr7, Tbl_Buyer.Fld_Name, Tbl_City.Fld_CityId AS Expr8, Tbl_City.Fld_CityName,
Tbl_TitleStatus.Fld_TitleStatus
FROM            Tbl_Vehicle INNER JOIN
                         Tbl_Year ON Tbl_Vehicle.Fld_YearId = Tbl_Year.Fld_YearId INNER JOIN
                         Tbl_LoadingPort ON Tbl_Vehicle.Fld_LoadingPortId = Tbl_LoadingPort.Fld_LoadingPortId INNER JOIN
                         Tbl_Destination ON Tbl_Vehicle.Fld_DestinationId = Tbl_Destination.Fld_DestinationId INNER JOIN
                         Tbl_Category ON Tbl_Vehicle.Fld_CatId = Tbl_Category.Fld_CatId INNER JOIN
                         Tbl_CarStatus ON Tbl_Vehicle.Fld_CarStatusId = Tbl_CarStatus.Fld_CarStatusId INNER JOIN
                         Tbl_Buyer ON Tbl_Vehicle.Fld_BuyerId = Tbl_Buyer.Fld_BuyerId INNER JOIN
                         Tbl_City ON Tbl_Vehicle.Fld_CityId = Tbl_City.Fld_CityId INNER JOIN
  Tbl_TitleStatus ON Tbl_Vehicle.Fld_TitleStatusId = Tbl_TitleStatus.Fld_TitleStatusId
						 Where  Tbl_Vehicle.Fld_AgentCustomer =" + Convert.ToInt32(DecryptString(BuyerId)) + " and  Tbl_Vehicle.Fld_LoadingPortId=" + Convert.ToInt32(DecryptString(LoadingPortId)) + " order by  Tbl_Vehicle.Fld_CarId desc");
            string ImagePath;
            string type;
            List<AllCars> results = new List<AllCars>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/Vehicle/" + dt.Rows[i]["Fld_Pic"].ToString();
                type = dt.Rows[i]["Fld_Year"].ToString() + dt.Rows[i]["Fld_CatName"].ToString();
                results.Add(new AllCars(dt.Rows[i]["Fld_CarId"].ToString(), type, dt.Rows[i]["Fld_Vin"].ToString(), dt.Rows[i]["Fld_Lot"].ToString(), Convert.ToDateTime(dt.Rows[i]["FromDispatch"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_CityName"].ToString(), dt.Rows[i]["Fld_LoadingPortName"].ToString(), dt.Rows[i]["Fld_TitleStatus"].ToString(), dt.Rows[i]["Fld_CarStatus"].ToString(), ImagePath));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<LoadingPort> ViewLoadingPort()
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT   * from Tbl_LoadingPort");
            List<LoadingPort> results = new List<LoadingPort>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                results.Add(new LoadingPort(dt.Rows[i]["Fld_LoadingPortId"].ToString(), dt.Rows[i]["Fld_LoadingPortName"].ToString(), dt.Rows[i]["Fld_Cost"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<CarStatus> ViewCarStatus()
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT   * from Tbl_CarStatus");
            List<CarStatus> results = new List<CarStatus>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                results.Add(new CarStatus(dt.Rows[i]["Fld_CarStatusId"].ToString(), dt.Rows[i]["Fld_CarStatus"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<ContainerStatus> ViewContainerStatus()
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT   * from Tbl_ContainerStatus");
            List<ContainerStatus> results = new List<ContainerStatus>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                results.Add(new ContainerStatus(dt.Rows[i]["Fld_ContainerStatusId"].ToString(), dt.Rows[i]["Fld_ContainerStatus"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllInvoiceType> ViewAllInvoiceType()
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT   * from Tbl_InvoiceType");
            List<AllInvoiceType> results = new List<AllInvoiceType>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                results.Add(new AllInvoiceType(dt.Rows[i]["Fld_InvoiceTypeId"].ToString(), dt.Rows[i]["Fld_InvoiceType"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<ContainerPictures> ViewOneContainerPictures(string ContainerNum)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT Tbl_ConGallery.*
FROM            Tbl_ConGallery
                         WHERE Tbl_ConGallery.Fld_ContainerNumber='" + DecryptString(ContainerNum) + "'");
            string ImagePath;
            List<ContainerPictures> results = new List<ContainerPictures>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/ContainerGallery/" + dt.Rows[i]["Fld_Pic"].ToString();
                results.Add(new ContainerPictures(dt.Rows[i]["Fld_PicId"].ToString(), ImagePath));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<ContainerDocuments> ViewOneContainerFiles(string ContainerNum)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@" select * from Tbl_ConDocs 
                         WHERE Fld_ContainerNumber='" + DecryptString(ContainerNum) + "'");
            string ImagePath;
            List<ContainerDocuments> results = new List<ContainerDocuments>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/ContainerDocument/" + dt.Rows[i]["Fld_File"].ToString();
                results.Add(new ContainerDocuments(dt.Rows[i]["Fld_FileId"].ToString(), dt.Rows[i]["Fld_FileName"].ToString(), ImagePath));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<ContainerCars> ViewOneContainerCars(string ContainerNum, string BuyerId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT  Tbl_Category.*,   Tbl_Year.*,   Tbl_Vehicle.*, Tbl_Container.*
FROM            Tbl_Vehicle INNER JOIN
                         Tbl_Container ON Tbl_Vehicle.Fld_CarId = Tbl_Container.Fld_CarId
INNER JOIN
                         Tbl_Year ON Tbl_Vehicle.Fld_YearId = Tbl_Year.Fld_YearId INNER JOIN
   Tbl_Category ON Tbl_Vehicle.Fld_CatId = Tbl_Category.Fld_CatId 
WHERE        (Tbl_Vehicle.Fld_ContainerNumber ='" + DecryptString(ContainerNum) + "') and(Tbl_Vehicle.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId)) + ")");
            string ImagePath;
            string type;
            List<ContainerCars> results = new List<ContainerCars>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                type = dt.Rows[i]["Fld_Year"].ToString() + " " + dt.Rows[i]["Fld_CatName"].ToString();
                ImagePath = "https://veroshipping.com/Upload/Vehicle/" + dt.Rows[i]["Fld_Pic"].ToString();
                results.Add(new ContainerCars(dt.Rows[i]["Fld_CarId"].ToString(), type, dt.Rows[i]["Fld_Vin"].ToString(), dt.Rows[i]["Fld_Lot"].ToString(), ImagePath));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllPayments> ViewAllPayments(string BuyerId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_Payment where Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId)) + " order by Fld_PaymentId desc");
            List<AllPayments> results = new List<AllPayments>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataTable dtType = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_PaymentType where Fld_PaymentTypeId=" + Convert.ToInt32(dt.Rows[i]["Fld_PaymentTypeId"].ToString()));
                results.Add(new AllPayments(Convert.ToDateTime(dt.Rows[i]["Fld_PaymentDate"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_PaymentNumber"].ToString(), dtType.Rows[0]["Fld_PaymentType"].ToString(), dt.Rows[i]["Fld_Description"].ToString(), dt.Rows[i]["Fld_Amount"].ToString(), dt.Rows[i]["Fld_PaymentId"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<AllPayments> CustomerViewAllPayments(string BuyerId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_CustomerPayment where Fld_AgentCustomer=" + Convert.ToInt32(DecryptString(BuyerId)) + " order by Fld_CustomerPaymentId desc");
            List<AllPayments> results = new List<AllPayments>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataTable dtType = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_PaymentType where Fld_PaymentTypeId=" + Convert.ToInt32(dt.Rows[i]["Fld_PaymentTypeId"].ToString()));
                results.Add(new AllPayments(Convert.ToDateTime(dt.Rows[i]["Fld_CustomerPaymentDate"].ToString()).ToShortDateString(), dt.Rows[i]["Fld_CustomerPaymentNumber"].ToString(), dtType.Rows[0]["Fld_PaymentType"].ToString(), dt.Rows[i]["Fld_CustomerDescription"].ToString(), dt.Rows[i]["Fld_CustomerAmount"].ToString(), dt.Rows[i]["Fld_CustomerPaymentId"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public AllPaymentsTotal ViewAllPaymentsTotal(string BuyerId)
        {
            DataTable dtBuyer = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_Buyer where  Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId)));
            string credit = dtBuyer.Rows[0]["Fld_Credit"].ToString();
            string PaymentAmount;
            string Applied;
            string Balance = "";
            DataTable dtTotalPay = PFUCommonCLass.Common.GetDataTableModify(@"select sum(cast(Fld_Amount as int)) as exp from Tbl_Payment
where Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId)));
            if (string.IsNullOrEmpty(dtTotalPay.Rows[0]["Exp"].ToString()))
            {
                PaymentAmount = "0";
            }
            else
            {
                PaymentAmount = dtTotalPay.Rows[0]["Exp"].ToString();
            }
            DataTable dtPaid = PFUCommonCLass.Common.GetDataTableModify(@"select sum(cast(Tbl_PaymentDetails.Fld_Applied as int)) as exp
 from Tbl_PaymentDetails
 inner join Tbl_Payment
 on Tbl_PaymentDetails.Fld_PaymentId=Tbl_Payment.Fld_PaymentId
 where Tbl_Payment.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId)));
            if (string.IsNullOrEmpty(dtPaid.Rows[0]["Exp"].ToString()))
            {
                Applied = "0";
            }
            else
            {
                Applied = dtPaid.Rows[0]["Exp"].ToString();
            }
            DataTable balance = PFUCommonCLass.Common.GetDataTableModify(@"SELECT distinct Tbl_Invoices.Fld_ID,sum(cast(Tbl_Invoices.Fld_TotalFees as int)) as exp2
from Tbl_Invoices
group by Tbl_Invoices.Fld_ID,Tbl_Invoices.Fld_BuyerId
having Tbl_Invoices.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId)));
            int balance22 = 0;
            if (balance.Rows.Count > 0)
            {
                foreach (DataRow dr in balance.Rows)
                {
                    balance22 += Convert.ToInt32(dr["exp2"].ToString());
                }
                int remain = balance22 - Convert.ToInt32(Applied);
                Balance = remain.ToString();
            }
            AllPaymentsTotal results = new AllPaymentsTotal(credit, PaymentAmount, Applied, Balance);
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public AllPaymentsTotal CustomerViewAllPaymentsTotal(string BuyerId)
        {
            DataTable dtBuyer = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_AgentCustomer where  Fld_AgentCustomer=" + Convert.ToInt32(DecryptString(BuyerId)));
            string credit = dtBuyer.Rows[0]["Fld_Credit"].ToString();
            string PaymentAmount;
            string Applied;
            string Balance = "";
            DataTable dtTotalPay = PFUCommonCLass.Common.GetDataTableModify(@"select sum(cast(Fld_CustomerAmount as int)) as exp from Tbl_CustomerPayment
where Fld_AgentCustomer=" + Convert.ToInt32(DecryptString(BuyerId)));
            if (string.IsNullOrEmpty(dtTotalPay.Rows[0]["Exp"].ToString()))
            {
                PaymentAmount = "0";
            }
            else
            {
                PaymentAmount = dtTotalPay.Rows[0]["Exp"].ToString();
            }
            DataTable dtPaid = PFUCommonCLass.Common.GetDataTableModify(@"select sum(cast(Tbl_CustomerPaymentDetails.Fld_CustomerApplied as int)) as exp
 from Tbl_CustomerPaymentDetails
 inner join Tbl_CustomerPayment
 on Tbl_CustomerPaymentDetails.Fld_CustomerPaymentId=Tbl_CustomerPayment.Fld_CustomerPaymentId
 where Tbl_CustomerPayment.Fld_AgentCustomer=" + Convert.ToInt32(DecryptString(BuyerId)));
            if (string.IsNullOrEmpty(dtPaid.Rows[0]["Exp"].ToString()))
            {
                Applied = "0";
            }
            else
            {
                Applied = dtPaid.Rows[0]["Exp"].ToString();
            }
            DataTable balance = PFUCommonCLass.Common.GetDataTableModify(@"SELECT distinct Tbl_AgentInvoices.Fld_ID,sum(cast(Tbl_AgentInvoices.Fld_TotalFees as int)) as exp2
from Tbl_AgentInvoices
group by Tbl_AgentInvoices.Fld_ID,Tbl_AgentInvoices.Fld_AgentCustomer
having Tbl_AgentInvoices.Fld_AgentCustomer=" + Convert.ToInt32(DecryptString(BuyerId)));
            int balance22 = 0;
            if (balance.Rows.Count > 0)
            {
                foreach (DataRow dr in balance.Rows)
                {
                    balance22 += Convert.ToInt32(dr["exp2"].ToString());
                }
                int remain = balance22 - Convert.ToInt32(Applied);
                Balance = remain.ToString();
            }
            AllPaymentsTotal results = new AllPaymentsTotal(credit, PaymentAmount, Applied, Balance);
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public AllPayments ViewOnePayment(string PaymentNumber)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_Payment where Fld_PaymentNumber='" + DecryptString(PaymentNumber) + "'");
            DataTable dtType = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_PaymentType where Fld_PaymentTypeId=" + Convert.ToInt32(dt.Rows[0]["Fld_PaymentTypeId"].ToString()));
            AllPayments results = new AllPayments(Convert.ToDateTime(dt.Rows[0]["Fld_PaymentDate"].ToString()).ToShortDateString(), dt.Rows[0]["Fld_PaymentNumber"].ToString(), dtType.Rows[0]["Fld_PaymentType"].ToString(), dt.Rows[0]["Fld_Description"].ToString(), dt.Rows[0]["Fld_Amount"].ToString(), dt.Rows[0]["Fld_PaymentId"].ToString());
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public AllPayments CustomerViewOnePayment(string PaymentId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_CustomerPayment where Fld_CustomerPaymentId="
+ Convert.ToInt32(DecryptString(PaymentId)));
            DataTable dtType = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_PaymentType where Fld_PaymentTypeId=" + Convert.ToInt32(dt.Rows[0]["Fld_PaymentTypeId"].ToString()));
            AllPayments results = new AllPayments(Convert.ToDateTime(dt.Rows[0]["Fld_CustomerPaymentDate"].ToString()).ToShortDateString(), dt.Rows[0]["Fld_CustomerPaymentNumber"].ToString(), dtType.Rows[0]["Fld_PaymentType"].ToString(), dt.Rows[0]["Fld_CustomerDescription"].ToString(), dt.Rows[0]["Fld_CustomerAmount"].ToString(), dt.Rows[0]["Fld_CustomerPaymentId"].ToString());
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<OnePaymentInvoices> ViewOnePaymentInvoices(string PaymentId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT  * from       Tbl_PaymentDetails 
WHERE       Fld_PaymentId=" + DecryptString(PaymentId));
            List<OnePaymentInvoices> results = new List<OnePaymentInvoices>();
            string Date = "";
            int amount = 0;
            string total = "";
            int remain = 0;
            string invId = "";
            string Con = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataTable dtInvoice = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_Invoices where Fld_ID='" + dt.Rows[i]["Fld_InvoiceNumber"].ToString() + "'");
                // LitRemain.Text = dtInvoice.Rows[0]["Fld_Remain"].ToString();
                try
                {
                    Date = Convert.ToDateTime(dtInvoice.Rows[0]["Fld_Date"].ToString()).ToShortDateString();
                    Con = dtInvoice.Rows[0]["Fld_ContainerNumber"].ToString();
                    if (Con == "0") { Con = "No Container"; }
                    int totalFees = 0;
                    foreach (DataRow dr in dtInvoice.Rows)
                    {
                        totalFees += Convert.ToInt32(dr["Fld_TotalFees"].ToString());
                    }
                    total = totalFees.ToString();
                    invId = dt.Rows[i]["Fld_InvoiceNumber"].ToString();
                    int amountNew = 0;
                    DataTable dtPayDetails = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_PaymentDetails where 
Fld_InvoiceNumber='" + dt.Rows[i]["Fld_InvoiceNumber"].ToString() +
                      "' and Fld_PaymentId<" + Convert.ToInt32(DecryptString(PaymentId)) + "  order by Fld_PaymentId desc");
                    if (dtPayDetails.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtPayDetails.Rows)
                        {
                            amountNew += Convert.ToInt32(dr["Fld_Applied"].ToString());
                        }
                    }
                    else
                    {
                        amountNew = 0;
                    }
                    amount = totalFees - amountNew;
                    DataTable dtPayDetailsAtTheMoment = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_PaymentDetails where 
Fld_InvoiceNumber='" + dt.Rows[i]["Fld_InvoiceNumber"].ToString() +
                      "' and Fld_PaymentId=" + Convert.ToInt32(DecryptString(PaymentId)) + "  order by Fld_PaymentId desc");
                    remain = amount - Convert.ToInt32(dtPayDetailsAtTheMoment.Rows[0]["Fld_Applied"].ToString());
                }
                catch
                {
                }
                results.Add(new OnePaymentInvoices(Date, invId, Con, amount.ToString(), total, remain.ToString(), dtInvoice.Rows[0]["Fld_RandomNumber"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<OnePaymentInvoices> CustomerViewOnePaymentInvoices(string PaymentId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"SELECT  * from       Tbl_CustomerPaymentDetails 
WHERE       Fld_CustomerPaymentId=" + Convert.ToInt32(DecryptString(PaymentId)));
            List<OnePaymentInvoices> results = new List<OnePaymentInvoices>();
            string Date = "";
            int amount = 0;
            string total = "";
            int remain = 0;
            string invId = "";
            string Con = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataTable dtInvoice = PFUCommonCLass.Common.GetDataTableModify("select *  from Tbl_AgentInvoices where Fld_ID='" + dt.Rows[i]["Fld_CustomerInvoiceNumber"].ToString() + "'");
                // LitRemain.Text = dtInvoice.Rows[0]["Fld_Remain"].ToString();
                try
                {
                    Date = Convert.ToDateTime(dtInvoice.Rows[0]["Fld_Date"].ToString()).ToShortDateString();
                    Con = dtInvoice.Rows[0]["Fld_ContainerNumber"].ToString();
                    if (Con == "0") { Con = "No Container"; }
                    int totalFees = 0;
                    foreach (DataRow dr in dtInvoice.Rows)
                    {
                        totalFees += Convert.ToInt32(dr["Fld_TotalFees"].ToString());
                    }
                    total = totalFees.ToString();
                    invId = dt.Rows[i]["Fld_CustomerInvoiceNumber"].ToString();
                    int amountNew = 0;
                    DataTable dtPayDetails = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_CustomerPaymentDetails where 
Fld_CustomerInvoiceNumber='" + dt.Rows[i]["Fld_CustomerInvoiceNumber"].ToString() +
                      "' and Fld_CustomerPaymentId<" + Convert.ToInt32(DecryptString(PaymentId)) + "  order by Fld_CustomerPaymentId desc");
                    if (dtPayDetails.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtPayDetails.Rows)
                        {
                            amountNew += Convert.ToInt32(dr["Fld_CustomerApplied"].ToString());
                        }
                    }
                    else
                    {
                        amountNew = 0;
                    }
                    amount = totalFees - amountNew;
                    DataTable dtPayDetailsAtTheMoment = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_CustomerPaymentDetails where 
Fld_CustomerInvoiceNumber='" + dt.Rows[i]["Fld_CustomerInvoiceNumber"].ToString() +
                      "' and Fld_CustomerPaymentId=" + Convert.ToInt32(DecryptString(PaymentId)) + "  order by Fld_CustomerPaymentId desc");
                    remain = amount - Convert.ToInt32(dtPayDetailsAtTheMoment.Rows[0]["Fld_CustomerApplied"].ToString());
                }
                catch
                {
                }
                results.Add(new OnePaymentInvoices(Date, invId, Con, amount.ToString(), total, remain.ToString(), dtInvoice.Rows[0]["Fld_RandomNumber"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<Rates> ViewRates(string BuyerId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_BuyerRates where Fld_BuyerId=" +
                   Convert.ToInt32(DecryptString(BuyerId)));
            string ImagePath;
            List<Rates> results = new List<Rates>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/Buyer/" + dt.Rows[i]["Fld_File"].ToString();
                results.Add(new Rates(ImagePath));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<Rates> ViewCanadaRates(string BuyerId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_BuyerRatesCanada where Fld_BuyerId=" +
                   Convert.ToInt32(DecryptString(BuyerId)));
            string ImagePath;
            List<Rates> results = new List<Rates>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/Buyer/" + dt.Rows[i]["Fld_File"].ToString();
                results.Add(new Rates(ImagePath));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<Rates> ViewChicagoRates(string BuyerId)
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_BuyerRatesChicago where Fld_BuyerId=" +
                   Convert.ToInt32(DecryptString(BuyerId)));
            string ImagePath;
            List<Rates> results = new List<Rates>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/Buyer/" + dt.Rows[i]["Fld_File"].ToString();
                results.Add(new Rates(ImagePath));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<TowingCharges> ViewTowingCharges()
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"
        SELECT *
        FROM Tbl_Costs
        INNER JOIN Tbl_Auction 
            ON Tbl_Costs.Fld_AuctionId = Tbl_Auction.Fld_AuctionId
    ");

            // ✅ SAFETY CHECK 1
            if (dt == null || dt.Rows.Count == 0)
            {
                return new List<TowingCharges>();
            }

            List<TowingCharges> results = new List<TowingCharges>();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string file = dt.Rows[i]["Fld_File"] == DBNull.Value
                    ? ""
                    : dt.Rows[i]["Fld_File"].ToString();

                string auctionId = dt.Rows[i]["Fld_AuctionId"] == DBNull.Value
                    ? ""
                    : dt.Rows[i]["Fld_AuctionId"].ToString();

                string auctionName = dt.Rows[i]["Fld_AuctionName"] == DBNull.Value
                    ? ""
                    : dt.Rows[i]["Fld_AuctionName"].ToString();

                string description = dt.Rows[i]["Fld_Des"] == DBNull.Value
                    ? ""
                    : dt.Rows[i]["Fld_Des"].ToString();

                string imagePath = string.IsNullOrEmpty(file)
                    ? ""
                    : "https://veroshipping.com/Upload/Costs/" + file;

                results.Add(new TowingCharges(
                    auctionId,
                    auctionName,
                    imagePath,
                    description
                ));
            }

            return results;
        }

        public List<TowingCharges> ViewCanadaTowingCharges()
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_CostsCanada
inner join Tbl_Auction 
on Tbl_CostsCanada.Fld_AuctionId=Tbl_Auction.Fld_AuctionId
");
            string ImagePath;
            List<TowingCharges> results = new List<TowingCharges>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/Costs/" + dt.Rows[i]["Fld_File"].ToString();
                results.Add(new TowingCharges(dt.Rows[i]["Fld_AuctionId"].ToString(), dt.Rows[i]["Fld_AuctionName"].ToString(), ImagePath, dt.Rows[i]["Fld_Des"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public List<TowingCharges> ViewChicagoTowingCharges()
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"select * from Tbl_CostsChicago
inner join Tbl_Auction 
on Tbl_CostsChicago.Fld_AuctionId=Tbl_Auction.Fld_AuctionId
");
            string ImagePath;
            List<TowingCharges> results = new List<TowingCharges>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ImagePath = "https://veroshipping.com/Upload/Costs/" + dt.Rows[i]["Fld_File"].ToString();
                results.Add(new TowingCharges(dt.Rows[i]["Fld_AuctionId"].ToString(), dt.Rows[i]["Fld_AuctionName"].ToString(), ImagePath, dt.Rows[i]["Fld_Des"].ToString()));
            }
            return results;
            //// Serialize the results as JSON
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
            //MemoryStream memoryStream = new MemoryStream();
            //serializer.WriteObject(memoryStream, results);
            //// Return the results serialized as JSON
            //string json = Encoding.Default.GetString(memoryStream.ToArray());
            //return json;
        }
        public CustomerDashboard ViewCustomerDashboard(string BuyerId, string Identity)
        {
            if (DecryptString(Identity) == "1")
            {
                int CarsNum = 0;
                int InvoiceNum = 0;
                int PayNum = 0;
                DataTable dtCars = PFUCommonCLass.Common.GetDataTableModify(@"select count(*) as count from Tbl_Vehicle where   Fld_AgentCustomer=" + Convert.ToInt32(DecryptString(BuyerId)));
                if (dtCars.Rows.Count > 0)
                {
                    CarsNum = Convert.ToInt32(dtCars.Rows[0]["count"].ToString());
                }
                DataTable dtInv = PFUCommonCLass.Common.GetDataTableModify(@"SELECT       
Count( distinct Tbl_AgentInvoices.Fld_ID) as count
FROM          
                          Tbl_AgentInvoices
 where
                 Tbl_AgentInvoices.Fld_AgentCustomer=" + Convert.ToInt32(DecryptString(BuyerId)));
                if (dtInv.Rows.Count > 0)
                {
                    //int sumCount = 0;
                    //foreach (DataRow dr in dtInv.Rows)
                    //{
                    //   sumCount +=Convert.ToInt32( dtInv.Rows[0]["count"].ToString());
                    //}
                    InvoiceNum = Convert.ToInt32(dtInv.Rows[0]["count"].ToString());
                }
                else
                {
                    InvoiceNum = 0;
                }
                DataTable dtPay = PFUCommonCLass.Common.GetDataTableModify(@"select count(*) as count 
from Tbl_CustomerPayment where Fld_AgentCustomer=" + Convert.ToInt32(DecryptString(BuyerId)));
                if (dtPay.Rows.Count > 0)
                {
                    PayNum = Convert.ToInt32(dtPay.Rows[0]["count"].ToString());
                }
                else
                {
                    PayNum = 0;
                }
                CustomerDashboard results = new CustomerDashboard(CarsNum.ToString(), InvoiceNum.ToString(), PayNum.ToString(), "");
                return results;
                //// Serialize the results as JSON
                //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
                //MemoryStream memoryStream = new MemoryStream();
                //serializer.WriteObject(memoryStream, results);
                //// Return the results serialized as JSON
                //string json = Encoding.Default.GetString(memoryStream.ToArray());
                //return json;
            }
            else
            {
                int CarsNum = 0;
                int InvoiceNum = 0;
                int PayNum = 0;
                int ConNum = 0;
                DataTable dtCars = PFUCommonCLass.Common.GetDataTableModify(@"select count(*) as count from Tbl_Vehicle where   Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId)));
                if (dtCars.Rows.Count > 0)
                {
                    CarsNum = Convert.ToInt32(dtCars.Rows[0]["count"].ToString());
                }
                DataTable dtInv = PFUCommonCLass.Common.GetDataTableModify(@"SELECT       
Count( distinct Tbl_Invoices.Fld_ID) as count
FROM            Tbl_Vehicle  right outer JOIN
                          Tbl_Invoices
 on Tbl_Invoices.Fld_CarId=Tbl_Vehicle.Fld_CarId
  left outer JOIN
                          Tbl_Boxes
 on Tbl_Invoices.Fld_BoxId=Tbl_Boxes.Fld_BoxId
					where
			(Tbl_Invoices.Fld_BoxId=-1
              and Tbl_Invoices.Fld_CarId=-1 and Tbl_Invoices.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId))
               + " ) or(     Tbl_Vehicle.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId))
          + ") or (	 Tbl_Boxes.Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId)) +
           " )  ");
                if (dtInv.Rows.Count > 0)
                {
                    //int sumCount = 0;
                    //foreach (DataRow dr in dtInv.Rows)
                    //{
                    //   sumCount +=Convert.ToInt32( dtInv.Rows[0]["count"].ToString());
                    //}
                    InvoiceNum = Convert.ToInt32(dtInv.Rows[0]["count"].ToString());
                }
                else
                {
                    InvoiceNum = 0;
                }
                DataTable dtPay = PFUCommonCLass.Common.GetDataTableModify(@"select count(*) as count from Tbl_Payment where Fld_BuyerId=" + Convert.ToInt32(DecryptString(BuyerId)));
                if (dtPay.Rows.Count > 0)
                {
                    PayNum = Convert.ToInt32(dtPay.Rows[0]["count"].ToString());
                }
                else
                {
                    PayNum = 0;
                }
                DataTable dtAll = PFUCommonCLass.Common.GetDataTableModify(@"SELECT  COUNT(DISTINCT dbo.Tbl_Container.Fld_ContainerNumber) AS Exp, dbo.Tbl_Vehicle.Fld_BuyerId
FROM   dbo.Tbl_Container INNER JOIN
             dbo.Tbl_Vehicle ON dbo.Tbl_Container.Fld_CarId = dbo.Tbl_Vehicle.Fld_CarId
GROUP BY  dbo.Tbl_Vehicle.Fld_BuyerId
HAVING (dbo.Tbl_Vehicle.Fld_BuyerId = " + DecryptString(BuyerId) + ")");
                if (dtAll.Rows.Count > 0)
                {
                    ConNum = Convert.ToInt32(dtAll.Rows[0]["Exp"].ToString());
                }
                else
                {
                    ConNum = 0;
                }
                CustomerDashboard results = new CustomerDashboard(CarsNum.ToString(), InvoiceNum.ToString(), PayNum.ToString(), ConNum.ToString());
                return results;
                //// Serialize the results as JSON
                //DataContractJsonSerializer serializer = new DataContractJsonSerializer(results.GetType());
                //MemoryStream memoryStream = new MemoryStream();
                //serializer.WriteObject(memoryStream, results);
                //// Return the results serialized as JSON
                //string json = Encoding.Default.GetString(memoryStream.ToArray());
                //return json;
            }
        }
        public AppVersion ViewAppVersion()
        {
            DataTable dt = PFUCommonCLass.Common.GetDataTableModify(@"Select Top(1)* From Tbl_AppVersion Order By Fld_Id Desc");
            AppVersion results = new AppVersion(dt.Rows[0]["Fld_Id"].ToString(), dt.Rows[0]["Fld_AndroidVersion"].ToString(), dt.Rows[0]["Fld_AppleVersion"].ToString());
            return results;
        }
    }
}
