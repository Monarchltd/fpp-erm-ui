
using System;
using System.Net.Http;
using System.Web.Mvc;
using System.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DotNet8.WebApi.Factory.Model;
using fppErm.Helpers;

using System.IO;
using System.Text;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Windows.Documents;
using System.Collections.Generic;
using fppErm.Models;

namespace fppErm.Controllers
{
    public class SendController : Controller
    {
        private HttpClient _client =    null;
        private string _baseurl =       null;

        public SendController()
        {
            _baseurl = ConfigurationManager.AppSettings["DEVorPROD"].Equals("dev") ? ConfigurationManager.AppSettings["DEV-API"] : ConfigurationManager.AppSettings["PROD-API"];
            _client = new HttpClient();
            _client.BaseAddress = new Uri(_baseurl);

        }

        [HttpPost]
        public ActionResult ViewSend()
        {
            string tender_id =      Request.Form["tenderId"] != null ? Request.Form["tenderId"].ToString() : TempData["tenderId"].ToString();
            var dwnFlag =           Request.QueryString["download"] != null ? Request.QueryString["download"] : "0";
            string tref =           Request.QueryString["tref"] != null ? Request.QueryString["tref"] : "0";
            string fname =          Request.QueryString["fname"] != null ? Request.QueryString["fname"] : "0";
            ViewBag.Username =      TempData["username"];
            TempData["tenderId"] =  tender_id;

            ViewBag.id =            tender_id;
            string supplier_name =  "";
            string suppTypestr =    "";

            //Upload edit.
            viewERMTenderModel editModel =      new viewERMTenderModel();
            editModel.ermTender =               new MasErmTenderModel_1();
            editModel.ermRequirements =         new TrnERMRequirements();
            string uploadEdit =                 Request.QueryString["uploadEdit"] != null ?       Request.QueryString["uploadEdit"] : "0";
            string tid =                        Request.Form["tid"] != null ?                     Request.Form["tid"].ToString() : "0";
            string edtcnbno =                   Request.Form["edtcnbno"] != null ?                Request.Form["edtcnbno"].ToString() : "0";
            string edtsupplyType =              Request.Form["edtsupplyType"] != null ?           Request.Form["edtsupplyType"].ToString() : "0";
            string edtcommissions =             Request.Form["edtcommissions"] != null ?          Request.Form["edtcommissions"].ToString() : "0";
            string edtcommissionstype =         Request.Form["edtcommissionstype"] != null ?      Request.Form["edtcommissionstype"].ToString() : "0";
            string edtfueltype_brown =          Request.Form["edtfueltype_brown"] != null ?       Request.Form["edtfueltype_brown"].ToString() : "0";
            string edtfueltype_green =          Request.Form["edtfueltype_green"] != null ?       Request.Form["edtfueltype_green"].ToString() : "0";
            string edtfueltype_carbon =         Request.Form["edtfueltype_carbon"] != null ?      Request.Form["edtfueltype_carbon"].ToString() : "0";
            string edtfueltype_selectgreen =    Request.Form["edtfueltype_selectgreen"] != null ? Request.Form["edtfueltype_selectgreen"].ToString() : "0";
            string edtnewlondps =               Request.Form["edtnewlondps"] != null ?            Request.Form["edtnewlondps"].ToString() : "0";
            string edtanalysisaq =              Request.Form["edtanalysisaq"] != null ?           Request.Form["edtanalysisaq"].ToString() : "0";
            string edtfillers =                 Request.Form["edtfillers"] != null ?              Request.Form["edtfillers"].ToString() : "0";
            string edtmopagreement =            Request.Form["edtmopagreement"] != null ?         Request.Form["edtmopagreement"].ToString() : "0";

            string edtreq_companyreg =          Request.Form["edtreq_companyreg"] != null ?       Request.Form["edtreq_companyreg"].ToString() : "0";
            string edtreq_energytype =          Request.Form["edtreq_energytype"] != null ?       Request.Form["edtreq_energytype"].ToString() : "0";
            string edtreq_paymentterms =        Request.Form["edtreq_paymentterms"] != null ?     Request.Form["edtreq_paymentterms"].ToString() : "0";
            string edtreq_contracttype =        Request.Form["edtreq_contracttype"] != null ?     Request.Form["edtreq_contracttype"].ToString() : "0";
            string edtreq_includedcommission =  Request.Form["edtreq_includedcommission"] != null ? Request.Form["edtreq_includedcommission"].ToString() : "0";
            string edtreq_paymentduration =     Request.Form["edtreq_paymentduration"] != null ?  Request.Form["edtreq_paymentduration"].ToString() : "0";
            string edtreq_dcda =                Request.Form["edtreq_dcda"] != null ?             Request.Form["edtreq_dcda"].ToString() : "0";
            string edtreq_subdeadline =         Request.Form["edtreq_subdeadline"] != null ?      Request.Form["edtreq_subdeadline"].ToString() : "0";
            string edtreq_comment =             Request.Form["edtreq_comment"] != null ?          Request.Form["edtreq_comment"].ToString() : "0";

            if (uploadEdit.Equals("1"))
            {
                editModel.ermTender.id =                  Convert.ToDouble(tid);
                editModel.ermTender.cnbno =               edtcnbno;
                editModel.ermTender.supplytype =          edtsupplyType;
                editModel.ermTender.commission =          Convert.ToDecimal(edtcommissions);
                editModel.ermTender.commission_type =     edtcommissionstype;
                editModel.ermTender.fueltype =            (edtfueltype_brown.Equals("0") ? "00" : edtfueltype_brown) +
                                                          (edtfueltype_green.Equals("0") ? "00" : edtfueltype_green) +
                                                          (edtfueltype_carbon.Equals("0") ? "00" : edtfueltype_carbon) +
                                                          (edtfueltype_selectgreen.Equals("0") ? "00" : edtfueltype_selectgreen);
                editModel.ermTender.newlondps =           edtnewlondps;
                editModel.ermTender.analysisaq =          edtanalysisaq;
                editModel.ermTender.fillers =             edtfillers;
                editModel.ermTender.mopagreement =        edtmopagreement;
                editModel.ermTender.udte =                DateTime.Now;
                editModel.ermTender.uusr =                ViewBag.Username;
            }

            if (uploadEdit.Equals("2"))
            {
                editModel.ermTender.id =                        Convert.ToDouble(tid);
                editModel.ermTender.comp_reg =                  edtreq_companyreg;
                editModel.ermTender.udte =                      DateTime.Now;
                editModel.ermTender.uusr =                      ViewBag.Username;
                editModel.ermRequirements.EnergyType =          edtreq_energytype;
                editModel.ermRequirements.PaymentTerms =        edtreq_paymentterms;
                editModel.ermRequirements.ContractType =        edtreq_contracttype;
                editModel.ermRequirements.IncludedCommission =  edtreq_includedcommission;
                editModel.ermRequirements.PaymentDuration =     edtreq_paymentduration;
                editModel.ermRequirements.Dcda_agent =          edtreq_dcda;
                editModel.ermRequirements.Submission_deadline = Convert.ToDateTime(edtreq_subdeadline);

            }
            //Upload edit.

            _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            ViewBag.edtResult =     null;
            try
            {
                HttpResponseMessage response =  _client.GetAsync("getTenderDetails/getTender?id=" + Convert.ToDouble(tender_id)).Result;
                var res =                       response.Content.ReadFromJsonAsync<viewERMTenderModel>().Result;
                nhh nhh =                       new nhh();
                ViewBag.nhhHeader =             nhh.nhhHeaders;
                gas gas =                       new gas();
                ViewBag.gasHeader =             gas.gasHeaders;

                if (res != null)
                {
                    HttpResponseMessage response1 = _client.GetAsync("getTenderDetails/getSuppliername?id=" + res.ermTender.supplier).Result;
                    supplier_name =                 response1.Content.ReadFromJsonAsync<string>().Result;
                }

                if (res.ermTender.fueltype != null)
                {
                    if (res.ermTender.fueltype.Substring(0, 2) == "BR")
                    {
                        ViewBag.FuelType = "Brown";
                    }

                    if (res.ermTender.fueltype.Substring(2, 2) == "GR")
                    {
                        ViewBag.FuelType += ", Green";
                    }

                    if (res.ermTender.fueltype.Substring(4, 2) == "CA")
                    {
                        ViewBag.FuelType += ", Carbon Zero Gas - Ecotricity";
                    }

                    if (res.ermTender.fueltype.Substring(6, 2) == "SG")
                    {
                        ViewBag.FuelType += ", Select Green";
                    }

                }

                switch (res.ermTender.supplytype)
                {
                    case "1": ViewBag.HhnhhGas = "Electric - Half Haourly"; suppTypestr = "Ele";  break;
                    case "2": ViewBag.HhnhhGas = "Electric - Non Half Haourly"; suppTypestr = "Ele";  break;
                    case "3": ViewBag.HhnhhGas = "Gas"; suppTypestr = "Gas";  break;
                    default: break;
                }

                res.ermTender.supplier = supplier_name;
                List<ViewSendSupplierModel> supplist = new List<ViewSendSupplierModel>();

                foreach (var supp in res.ermSuppliers)
                {
                    HttpResponseMessage response2 = _client.GetAsync("getTenderDetails/getSuppliername?id=" + supp.SupplierId).Result;
                    supplist.Add(new ViewSendSupplierModel()
                    {
                        id =                supp.SupplierId.ToString(),
                        suppliername =      response2.Content.ReadFromJsonAsync<string>().Result,
                        InvitationToTender =supp.InvitationToTender,
                        EmailIds =          supp.EmailIds
                    });
                }
                ViewBag.supplist =              supplist;
                ViewBag.Result =                res;
                ViewBag.edtResult =             res;
                ViewBag.edtSubmission_deadline =ViewBag.edtResult.ermRequirements.Submission_deadline.ToString("yyyy-MM-dd");
                ViewBag.brown =                 ViewBag.edtResult.ermTender.fueltype.Substring(0, 2);
                ViewBag.green =                 ViewBag.edtResult.ermTender.fueltype.Substring(2, 2);
                ViewBag.eco =                   ViewBag.edtResult.ermTender.fueltype.Substring(4, 2);
                ViewBag.selectgreen =           ViewBag.edtResult.ermTender.fueltype.Substring(6, 2);

                if (res.ermAnalysisHeader != null)
                {
                    var analysisTemplate = res.ermAnalysisHeader.Where(x => x.filename.ToLower().Trim() == "analysistemplate").ToList();
                    List<ErmAnalysisHeader> ermAnalysishdr_at = new List<ErmAnalysisHeader>();
                    foreach (var analysis in analysisTemplate)
                    {
                        analysis.filename = "v" + analysis.version.Trim() + "_" + suppTypestr + "_AnalyzeTemplate.xlsx";
                        ermAnalysishdr_at.Add(analysis);
                    }
                    ViewBag.ermAnalysishdr_at = ermAnalysishdr_at;

                    var multianalysisTemplate = res.ermAnalysisHeader.Where(x => x.filename.ToLower().Trim() == "multianalysistemplate").ToList();
                    List<ErmAnalysisHeader> ermMltiAnalysishdr_at = new List<ErmAnalysisHeader>();
                    foreach (var analysis in multianalysisTemplate)
                    {
                        analysis.filename = "v" + analysis.version.Trim() + "_" + suppTypestr + "_MultiAnalyzeTemplate.xlsx";
                        ermMltiAnalysishdr_at.Add(analysis);
                    }
                    ViewBag.ermMltiAnalysishdr_at = ermMltiAnalysishdr_at;
                }

            }
            catch (Exception ex)
            {
            }

            TempData["username"] =      ViewBag.Username;
            TempData["iconClicked"] =   "";

            ViewBag.Result.ermTender.commission =         Math.Round(ViewBag.Result.ermTender.commission, 3);
            ViewBag.PaymentTerms = ViewBag.Result.ermRequirements.PaymentTerms.Equals("1") ? "BACS" :
                                                           ViewBag.Result.ermRequirements.PaymentTerms.Equals("2") ? "DD" : "";
            ViewBag.EnergyType =   ViewBag.Result.ermRequirements.EnergyType.Equals("1") ? "Electricity" :
                                                           ViewBag.Result.ermRequirements.EnergyType.Equals("2") ? "Electricity" :
                                                            ViewBag.Result.ermRequirements.EnergyType.Equals("3") ? "Gas" : "";

            if (dwnFlag == "1")
            {
                try
                {
                    return Download(tref, fname);
                }
                catch (Exception ex)
                {
                }
            }
            
            ViewBag.isSelected =    "selected";
            ViewBag.isChecked =     "checked";

            return View();

        }

        public ActionResult SendMail()
        {
            ViewBag.MailSent = false;
            string tender_id = Request.Form["tenderId"] != null ? Request.Form["tenderId"].ToString() : "0";
            ViewBag.Username = TempData["username"];

            ViewBag.id = tender_id;

            _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                TempData["username"] =      ViewBag.Username;
                TempData["iconClicked"] =   "";
                string bacsordd =           String.Empty;

                if (Convert.ToInt32(tender_id) > 0)
                {
                    HttpResponseMessage response =  _client.GetAsync("getTenderDetails/getTender?id=" + Convert.ToDouble(tender_id)).Result;
                    var res =                       response.Content.ReadFromJsonAsync<viewERMTenderModel>().Result;
                    TempData["sendEmail"] =         res;
                    nhh nhh =                       new nhh();
                    ViewBag.nhhHeader =             nhh.nhhHeaders;

                    if (res != null)
                    {
                        res.ermTender.fillers = res.ermTender.fillers == "Y" ? "Monarch" : res.ermTender.fillers;
                        //Validate BACS and DD
                        bacsordd =                          res.ermRequirements.PaymentTerms == "1" ? "BACS" : "DD";
                        string chkbacsordd = String.Empty;

                        if (res.ermTender.supplytype == "3")
                        {
                            chkbacsordd = res.ermDetailGAS[0] != null ? res.ermDetailGAS[0].Payment_method.Trim() : "";
                        }
                        else
                        {
                            chkbacsordd = res.ermDetailNHH[0] != null ? res.ermDetailNHH[0].Payment_Method.Trim() : "";
                        }

                        res.ermRequirements.PaymentTerms =  bacsordd;
                        ViewBag.Bacsordd_valid =            (bacsordd == chkbacsordd) ? "Match - "+ chkbacsordd : "Not Matching - "+ chkbacsordd;
                    }

                    ViewBag.Result =                res;
                    ViewBag.Sitecount =             res.ermDetailNHH.Count;

                    string fueltype = res.ermTender.fueltype.ToString();

                    if (fueltype.Substring(0, 2) == "BR")
                        fueltype = "Brown";
                    if (fueltype.Substring(1, 2) == "GR")
                        fueltype = "Green";
                    if (fueltype.Substring(3, 2) == "CA")
                        fueltype = "Carbon Zero";
                    if (fueltype.Substring(3, 2) == "SG")
                        fueltype = "Select Green";

                    ViewBag.fueltype = fueltype;

                }
                else
                {
                    string[] emails =   { "SenthilRaja.Dhesign@welcomeenergy.co.uk", "Tamzyn.Elliott-Pullen@eic.co.uk", "Guy.Macdougall-Mitchell@eic.co.uk" };

                    string[] splittext = ViewBag.Username.Split('.');

                    string searchname = ViewBag.Username;

                    if (splittext.Length > 0)
                    {
                        searchname = ViewBag.Username.Split('.')[0];
                    }

                    string mailto =         emails.Where(i => i.ToLower().Contains(searchname.ToLower())).FirstOrDefault();
                    var res =               (viewERMTenderModel)TempData["sendEmail"];

                    if (res != null)
                    {
                        res.ermTender.fillers = res.ermTender.fillers == "Y" ? "Monarch" : res.ermTender.fillers;
                    }

                    ViewBag.Result =        res;
                    TempData["sendEmail"] = res;
                    ViewBag.id =            res.ermTender.id;
                    string tenderref =      res.ermUploads.Count > 0 ? res.ermUploads[0].tenderref.ToString() : "-noattach-";

                    tenderref = AppDomain.CurrentDomain.BaseDirectory + @"Uploads~";

                    foreach (var obj in res.ermUploads)
                    {
                        if (obj.upload_file.Trim().Length > 0)
                            tenderref += obj.tenderref.ToString() + "\\" + obj.upload_file.ToString() + "~";
                    }

                    string guid =           res.ermHeader.TenderRef.ToString();
                    var uploadPath =        Path.Combine(AppDomain.CurrentDomain.BaseDirectory + @"\Uploads", guid);
                    string subject =        CreateItemFromTemplate(res, uploadPath);
                    string spath =          "sendEmail/sndEmail?foldername=" + Uri.EscapeDataString(uploadPath) + 
                                            "&subjectline=" + subject + 
                                            "&mailto=" + mailto +
                                            "&tenderid=" + res.ermTender.id +
                                            "&username=" + ViewBag.Username +
                                            "&tenderref=" + tenderref;

                    //HttpResponseMessage sendEmailresponse = _client.GetAsync(spath).Result;
                    HttpResponseMessage sendEmailresponse = _client.GetAsync(spath).GetAwaiter().GetResult();

                    ViewBag.MailSent = true;
                }

            }
            catch (System.Exception ex)
            {
                ViewBag.MailSent =      false;
                ViewBag.Result =        (viewERMTenderModel)TempData["sendEmail"];
                TempData["sendEmail"] = (viewERMTenderModel)TempData["sendEmail"]; ;
            }

            return View();

        }

        public string CreateItemFromTemplate(viewERMTenderModel emailData, string folderpath)
        {
            string retval = "";
            try
            {
                StringBuilder emailTemplate = new StringBuilder();
                emailTemplate.AppendLine("<html><body><p><b>[TEXT-1]</b></p>");
                emailTemplate.AppendLine("<p><b>[TEXT-2]</b></p>");
                emailTemplate.AppendLine("<p>Company Number: [TEXT-3]</p>");
                emailTemplate.AppendLine("<p>Price Under [TEXT-4]</p>");
                emailTemplate.AppendLine("<p>[TEXT-5]</p>");
                emailTemplate.AppendLine("<p><b>[TEXT-6]</b></p>");
                emailTemplate.AppendLine("<p>[TEXT-7]</p>");
                emailTemplate.AppendLine("<table>");
                emailTemplate.AppendLine("<tr><td>Payment term(s):</td><td>[TEXT-8]</td></tr>");
                emailTemplate.AppendLine("<tr><td>Payment duration(s):</td><td>[TEXT-9]</td></tr>");
                emailTemplate.AppendLine("<tr><td>Energy type(s):</td><td>[TEXT-10]</td></tr>");
                emailTemplate.AppendLine("<tr><td>Contract type(s):</td><td>Fully Fixed including all pass through charges</td></tr>");
                emailTemplate.AppendLine("<tr><td>Contract Start Date:</td><td>[TEXT-11]</td></tr>");
                emailTemplate.AppendLine("<tr><td>Contract Duration(s):</td><td>End Date [TEXT-12]</td></tr>");
                emailTemplate.AppendLine("<tr><td>Included commission:</td><td>[TEXT-13]</td></tr>");
                emailTemplate.AppendLine("<tr><td>Micro Business</td><td>[TEXT-14]</td></tr>");
                emailTemplate.AppendLine("<tr><td>DC/DA Agent (HH, P272 and AMR):</td><td>[TEXT-15]</td></tr>");
                emailTemplate.AppendLine("<tr><td>Billing</td><td>Original paper invoices to be sent to EIC partnership   Head Office.</td></tr>");
                emailTemplate.AppendLine("<tr><td></td><td>E-bills to be emailed to e.billing@eic.co.uk<br/>Online access to copy invoices to be provided to EIC partnership</td></tr>");
                emailTemplate.AppendLine("</table>");
                emailTemplate.AppendLine("<p><b>Can you please supply EAC and Take or Pay conditions, when supplying your prices.</b></p>");
                emailTemplate.AppendLine("<p><b>Please confirm that you can register and support smets2 meters also Targeted Charging Review (TCR) is included in this quote.</b></p>");
                emailTemplate.AppendLine("<p><b>Submission</b></p>");
                emailTemplate.AppendLine("<table>");
                emailTemplate.AppendLine("<tr><td>Tenders should be emailed to:</td><td>EnergyTendersTeam@eic.co.uk</td></tr>");
                emailTemplate.AppendLine("<tr><td>Submission deadline:</td><td>[TEXT-16]</td></tr>");
                emailTemplate.AppendLine("</table><br/>");
                emailTemplate.AppendLine("<p>Please include your latest terms and conditions and ensure that you provide your most competitive price as you may not get another opportunity to re-tender. All submissions including re-quotes must comply with the requirements in this ITT, any variations made by EIC partnership   will be confirmed in writing only. Any late, incomplete, incorrect or non-confirming tenders may be disqualified by EIC partnership   without further notice.</p>");
                emailTemplate.AppendLine("<p>By submitting an offer for this ITT you agree that your submission is bona-fide, correct and complies with the requirement. The requirement within this ITT will prevail over any supply terms and conditions provided unless non-conformances are clearly highlighted and accepted in writing by EIC partnership</p>");
                emailTemplate.AppendLine("<p>Kind regards,</p></body></html>");

                emailTemplate.Replace("[TEXT-1]", "Dear Sir/Madam,");

                foreach (var itm in emailData.ermSuppliers)
                {
                    retval = itm.InvitationToTender;
                }

                string analysisaq =     emailData.ermTender.analysisaq.Equals("MONAR") ? "Monarch" : emailData.ermTender.analysisaq.Equals("SUPPL") ? "Supplier" : "Half-Hourly Data";
                string paymentterms =   emailData.ermRequirements.PaymentTerms == "1" ? "BACS" : "DD";
                string fueltype =       emailData.ermTender.fueltype.Substring(0, 2) == "BR" ? "Brown" : emailData.ermTender.fueltype.Substring(2, 2) == "GR" ? "Green" : emailData.ermTender.fueltype.Substring(4, 2) == "CA" ? "Carbon Zero Gas - Ecotricity" : "Select Green";

                emailTemplate.Replace("[TEXT-2]",   retval);
                emailTemplate.Replace("[TEXT-3]",   emailData.ermTender.comp_reg);
                emailTemplate.Replace("[TEXT-4]",   analysisaq);
                emailTemplate.Replace("[TEXT-5]",   "EIC partnership has been appointed by Futures to assist with its energy procurement requirements. You have been invited to participate in this mini-competition for the provision of electricity supplies under Lot 1 within the DPS agreement referenced above.");
                emailTemplate.Replace("[TEXT-6]",   "Requirements");
                emailTemplate.Replace("[TEXT-7]",   "For the sites listed in the attached schedule please provide quotations for supply including the following options:");
                emailTemplate.Replace("[TEXT-8]",   paymentterms);
                emailTemplate.Replace("[TEXT-9]",   emailData.ermRequirements.ContractDuration + " days");
                emailTemplate.Replace("[TEXT-10]",  fueltype);
                emailTemplate.Replace("[TEXT-11]",  emailData.ermRequirements.Contract_startdate.ToString("dd/MM/yyyy"));
                emailTemplate.Replace("[TEXT-12]",  emailData.ermRequirements.Contract_enddate.ToString("dd/MM/yyyy"));
                emailTemplate.Replace("[TEXT-13]",  emailData.ermRequirements.IncludedCommission);
                emailTemplate.Replace("[TEXT-14]",  "No");
                emailTemplate.Replace("[TEXT-15]",  "Stark (supplier nomination)");
                emailTemplate.Replace("[TEXT-16]",  emailData.ermRequirements.Submission_deadline.ToString("dd/MM/yyyy"));


                using (StreamWriter sw = new StreamWriter(folderpath + "\\email.txt"))
                {
                    sw.WriteLine(emailTemplate.ToString());
                }

            }
            catch (Exception ex)
            {

            }
            return retval;
        }

        [HttpPost]
        public ActionResult Download(string tenderref, string fname)
        {
            string path = Path.Combine(Server.MapPath("~\\Uploads"), tenderref, fname);

            //Read the File data into Byte Array.
            byte[] bytes = System.IO.File.ReadAllBytes(path);

            //Send the File to Download.
            return File(bytes, "application/octet-stream", fname);
        }
    }
}