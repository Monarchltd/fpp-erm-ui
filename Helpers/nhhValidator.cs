using DotNet8.WebApi.Factory.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace fppErm.Helpers
{
    public class nhhValidator
    {
        public List<string> nhhValidation(MasErmTenderModel_3 model)
        {
            List<string> result = new List<string>();
            try
            {
                //count of records.
                int count_of_records = model.TrnERMTenderDetails.Count;

                //check supplier blank data
                int locationref =              model.TrnERMTenderDetails.Where(x => x.Location_Ref.Trim().Length > 0).Count();
                int supplier =                 model.TrnERMTenderDetails.Where(x => x.Supplier.Trim().Length > 0).Count();
                //int last_bill_date =           model.TrnERMTenderDetails.Where(x => x.LastBill_Date.Trim().Length > 0).Count();
                //int last_bill_date_supplier =  model.TrnERMTenderDetails.Where(x => x.LastBill_Date_Supplier.Trim().Length > 0).Count();
                int duplicateLocref =          model.TrnERMTenderDetails.Select(x => x.Location_Ref).Distinct().ToList().Count();
                int duplicatemsn =             model.TrnERMTenderDetails.Select(x => x.Mpan_Core).Distinct().ToList().Count();
                int startdate =                model.TrnERMTenderDetails.Where(x => x.Start_Date.ToString().Trim().Length > 0).Count();

                int duplicate_locref_msn =     model.TrnERMTenderDetails.Select(x => (x.Location_Ref.Trim()+x.Mpan_Core.Trim())).Distinct().ToList().Count();

                //if (locationref != count_of_records)
                //{
                //    result.Add("Location reference - has blank values.");
                //}

                if (supplier != count_of_records )
                {
                    result.Add("Supplier - has blank values.");
                }

                if (startdate != count_of_records )
                {
                    result.Add("Start Date - has blank values.");
                }

                if (duplicate_locref_msn != count_of_records )
                {
                    result.Add("Location ref / Meter Serial No - duplicates identified.");
                }

                //if (last_bill_date != count_of_records )
                //{
                //    result.Add("Last bill date - has blank values.");
                //}

                //if (last_bill_date_supplier != count_of_records )
                //{
                //    result.Add("last bill date supplier - has blank values.");
                //}

                //if (duplicateLocref < count_of_records)
                //{
                //    result.Add("Location Ref - duplicates identified");
                //}

                //if (duplicatemsn < count_of_records)
                //{
                //    result.Add("Meter Serial No - duplicates identified");
                //}

                if (result.Count > 0)
                {
                    result.Insert(0, "Upload file has errors !!! Click Previous button, correct the file and re-upload.");
                }

                try
                {
                    var day_rate = model.TrnERMTenderDetails.Select(x => Convert.ToDecimal(x.DayRate.Trim().Length > 0 ? x.DayRate.Trim() : "0")).ToList();
                    var night_rate = model.TrnERMTenderDetails.Select(x => Convert.ToDecimal(x.NightRate.Trim().Length > 0 ? x.NightRate.Trim() : "0")).ToList();
                    var eve_rate = model.TrnERMTenderDetails.Select(x => Convert.ToDecimal(x.EveningRate.Trim().Length > 0 ? x.EveningRate.Trim() : "0")).ToList();
                    var avail_rate = model.TrnERMTenderDetails.Select(x => Convert.ToDecimal(x.AvailRate.Trim().Length > 0 ? x.AvailRate.Trim() : "0")).ToList();

                }
                catch (Exception ex)
                {
                    result.Add("Day Rate / Nigh Rate / Evening Rate / Avail Rate - value has error, check the file.");

                }

            }
            catch (Exception ex)
            {

            }
            return result;
        }
    }
}