using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PaypaloutCheck
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private string connString = "Data Source=127.0.0.1;Initial Catalog=MLS42Wins;Integrated Security=False;Persist Security Info=False;User ID=mls42Adm;Password=MLs42@19Yg^78{Cle}Yg0O;Connection Timeout=300";
        private void button1_Click(object sender, EventArgs e)
        {

            var basicAction = "https://api-m.paypal.com";
            var tokenAction = "/v1/oauth2/token";
            String username = "ASR3Hx4GWZljCwWGU_dkdaKi6MNvIRjX8A8b4r2t-q1d8sT2RkZ_84VDno8b-g2wdrTm3nNBDB8JqkFV";
            String password = "EIEzGYZQHqS7EpwLY1wPVmr9HAHntgqnBR0By4wGvXQSjSUqytNtSCnhJAB2TLDktyz1tY5wDtF77VJG";
            String encoded = System.Convert.ToBase64String(System.Text.Encoding.GetEncoding("ISO-8859-1").GetBytes(username + ":" + password));

            //Form Data
            var formData = "grant_type=client_credentials";
            var encodedFormData = Encoding.ASCII.GetBytes(formData);

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(basicAction + tokenAction);
            request.ContentType = "application/x-www-form-urlencoded";
            request.Method = "POST";
            request.ContentLength = encodedFormData.Length;
            request.Headers.Add("Authorization", "Basic " + encoded);
            request.PreAuthenticate = true;

            using (var stream = request.GetRequestStream())
            {
                stream.Write(encodedFormData, 0, encodedFormData.Length);
            }

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
            dynamic resp = JsonConvert.DeserializeObject(responseString);
            var access_token = resp["access_token"];
            var token_type = resp["token_type"];
            var auth = token_type.ToString() + " " + access_token.ToString();
            HttpWebRequest itemReq = (HttpWebRequest)HttpWebRequest.Create(this.txtItemAction.Text);
            itemReq.Method = "GET";
            itemReq.Headers.Add("Authorization", auth);
            itemReq.ContentType = "application/json";
            itemReq.Method = "GET";
            itemReq.Accept = "application/json";
            var itemResult = "";
            try
            {
                using (WebResponse wr = itemReq.GetResponse())
                {
                    //在这里对接收到的页面内容进行处理 
                    using (Stream stream = wr.GetResponseStream())
                    {
                        StreamReader reader = new StreamReader(stream, Encoding.UTF8);
                        itemResult = reader.ReadToEnd();
                        txtResult.Text = itemResult;
                    }
                }
            }
            catch (WebException ex)
            {
                using (WebResponse exresp = ex.Response)
                {
                    using (Stream data = exresp.GetResponseStream())
                    {
                        StreamReader sr = new StreamReader(data);
                        var info = sr.ReadToEnd();
                        txtResult.Text = txtResult.Text + "\r\n Exception \r\n" + info;
                        return;
                    }
                }
            }
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            checkStatus();
        }
        private string checkPayoutStatus(string payoutItemAction)
        {
            var basicAction = "https://api-m.paypal.com";
            var tokenAction = "/v1/oauth2/token";
            String username = "ASR3Hx4GWZljCwWGU_dkdaKi6MNvIRjX8A8b4r2t-q1d8sT2RkZ_84VDno8b-g2wdrTm3nNBDB8JqkFV";
            String password = "EIEzGYZQHqS7EpwLY1wPVmr9HAHntgqnBR0By4wGvXQSjSUqytNtSCnhJAB2TLDktyz1tY5wDtF77VJG";
            String encoded = System.Convert.ToBase64String(System.Text.Encoding.GetEncoding("ISO-8859-1").GetBytes(username + ":" + password));

            //Form Data
            var formData = "grant_type=client_credentials";
            var encodedFormData = Encoding.ASCII.GetBytes(formData);

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(basicAction + tokenAction);
            request.ContentType = "application/x-www-form-urlencoded";
            request.Method = "POST";
            request.ContentLength = encodedFormData.Length;
            request.Headers.Add("Authorization", "Basic " + encoded);
            request.PreAuthenticate = true;

            using (var stream = request.GetRequestStream())
            {
                stream.Write(encodedFormData, 0, encodedFormData.Length);
            }

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
            dynamic resp = JsonConvert.DeserializeObject(responseString);
            var access_token = resp["access_token"];
            var token_type = resp["token_type"];
            var auth = token_type.ToString() + " " + access_token.ToString();
            HttpWebRequest itemReq = (HttpWebRequest)HttpWebRequest.Create(payoutItemAction);
            itemReq.Method = "GET";
            itemReq.Headers.Add("Authorization", auth);
            itemReq.ContentType = "application/json";
            itemReq.Method = "GET";
            itemReq.Accept = "application/json";
            var itemResult = "";
            try
            {
                using (WebResponse wr = itemReq.GetResponse())
                {
                    //在这里对接收到的页面内容进行处理 
                    using (Stream stream = wr.GetResponseStream())
                    {
                        StreamReader reader = new StreamReader(stream, Encoding.UTF8);
                        itemResult = reader.ReadToEnd();
                        return itemResult;
                    }
                }
            }
            catch (WebException ex)
            {
                using (WebResponse exresp = ex.Response)
                {
                    using (Stream data = exresp.GetResponseStream())
                    {
                        StreamReader sr = new StreamReader(data);
                        var info = sr.ReadToEnd();
                        return "Exception-> " + info;
                    }
                }
            }
        }
        private bool TimmerIsStart = false;
        System.Timers.Timer timer;
        private void btnStartTimmer_Click(object sender, EventArgs e)
        {
            if (TimmerIsStart) return;
            this.txtResult.Text = this.txtResult.Text + "\r\n" + "start timmer:" + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") + "\r\n";
            TimmerIsStart = true;
            timer = new System.Timers.Timer();
            timer.Enabled = true;
            timer.Interval = 7200000;//执行间隔时间,单位为毫秒  
            timer.Start();
            timer.Elapsed += new System.Timers.ElapsedEventHandler(Timer_ExecCheckStatus);
            checkStatus();
        }
        private void Timer_ExecCheckStatus(object sender, System.Timers.ElapsedEventArgs e)
        {
            checkStatus();
        }
        private void checkStatus()
        {

            this.txtResult.Text = this.txtResult.Text + "\r\n" + "check status process->:" + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") + "\r\n";
            var conn = new SqlConnection(connString);
            var sql = "SELECT Id, WithdrawLedgerId, PayoutItemAction, ExceptionInfo, HasException FROM mem.MemberPaypalPayout where TransactionStatus in( 'PENDING', 'UNCLAIMED', 'ONHOLD' ) or (TransactionStatus is NULL and len(PayoutItemAction) > 50)";
            DataSet ds = new DataSet();
            try
            {
                conn.Open();      //打开数据库  
                SqlDataAdapter payoutAdp = new SqlDataAdapter(sql, conn);
                payoutAdp.Fill(ds);
                foreach (DataTable table in ds.Tables)
                {
                    foreach (DataRow dr in table.Rows)
                    {
                        var id = int.Parse(dr["Id"].ToString());
                        var withdrawId = int.Parse(dr["WithdrawLedgerId"].ToString());
                        var payoutAction = dr["PayoutItemAction"].ToString();
                        var exceptionInfo = dr["ExceptionInfo"].ToString();
                        var hasException = dr["HasException"].ToString();
                        if (string.IsNullOrEmpty(payoutAction) == false)
                        {
                            var checkResult = checkPayoutStatus(payoutAction);
                            if (checkResult.IndexOf("Exception->") >= 0)
                            {
                                string iSql = "INSERT INTO mem.MemberPaypalPayoutStatus(PayoutId,TransactionStatus,SysStatus,Message,CreatedOn) values(" + id + ", 'Exception', 'Exception', '" + checkResult.Replace("'", "") + "',sysdatetime())";
                                SqlCommand cmd = new SqlCommand(iSql, conn);
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                dynamic checkResp = JsonConvert.DeserializeObject(checkResult);
                                var transStatus = checkResp["transaction_status"].ToString().Replace("'", "");
                                string iSql = "INSERT INTO mem.MemberPaypalPayoutStatus(PayoutId,TransactionStatus,SysStatus,Message,CreatedOn) values(" + id + ", '" + transStatus + "', '" + transStatus + "', '" + checkResult.Replace("'", "") + "',sysdatetime())";
                                SqlCommand cmd = new SqlCommand(iSql, conn);
                                cmd.ExecuteNonQuery();
                                string uPayoutSql = "update mem.MemberPaypalPayout set TransactionStatus = '" + transStatus + "' where Id = " + id;
                                SqlCommand cmdPout = new SqlCommand(uPayoutSql, conn);
                                cmdPout.ExecuteNonQuery();
                                if ("SUCCESS".Equals(transStatus))
                                {
                                    string uWSql = "update mem.WithdrawLedger set Status = 1, StepPending = 0, StepSuccess = 1, UpdatedOn = sysdatetime(), Memo = ''  where Id = " + withdrawId;
                                    SqlCommand cmdW = new SqlCommand(uWSql, conn);
                                    cmdW.ExecuteNonQuery();
                                    
                                }
                                else if ("FAILED".Equals(transStatus) || "RETURNED".Equals(transStatus) || "REVERSED".Equals(transStatus))
                                {
                                    string uWSql = "update mem.WithdrawLedger set Status = 4, StepPending = 0, StepSuccess = 0, Memo = '"+ transStatus + "', UpdatedOn = sysdatetime()  where Id = " + withdrawId;
                                    SqlCommand cmdW = new SqlCommand(uWSql, conn);
                                    cmdW.ExecuteNonQuery();
                                }
                                else
                                {
                                    string uWSql = "update mem.WithdrawLedger  set Memo = '" + transStatus + "', UpdatedOn = sysdatetime()  where Id = " + withdrawId;
                                    SqlCommand cmdW = new SqlCommand(uWSql, conn);
                                    cmdW.ExecuteNonQuery();
                                }
                            }
                        }
                        else
                        {
                            if("1".Equals(hasException) && exceptionInfo != null)
                            {
                                if(exceptionInfo.ToUpper().IndexOf("INSUFFICIENT_FUNDS") > 0)
                                {
                                    string iSql = "INSERT INTO mem.MemberPaypalPayoutStatus(PayoutId,TransactionStatus,SysStatus,Message,CreatedOn) values(" + id + ", 'Exception', 'Exception', 'INSUFFICIENT_FUNDS',sysdatetime())";
                                    SqlCommand cmd = new SqlCommand(iSql, conn);
                                    cmd.ExecuteNonQuery();

                                    string uPayoutSql = "update mem.MemberPaypalPayout set TransactionStatus = 'ERROR_REFUND' where Id = " + id;
                                    SqlCommand cmdPout = new SqlCommand(uPayoutSql, conn);
                                    cmdPout.ExecuteNonQuery();


                                    string uWSql = "update mem.WithdrawLedger set Status = 4, StepPending = 0, StepSuccess = 0, Memo = 'Error Refund', UpdatedOn = sysdatetime()  where Id = " + withdrawId;
                                    SqlCommand cmdW = new SqlCommand(uWSql, conn);
                                    cmdW.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception exe)
            {
                this.txtResult.Text = this.txtResult.Text + exe.Message + exe.ToString();
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();      //关闭数据库  
                conn.Dispose();
            }
        }
        //SUCCESS.Funds have been credited to the recipient’s account.
        //FAILED.This payout request has failed, so funds were not deducted from the sender’s account.
        //PENDING.Your payout request was received and will be processed.
        //UNCLAIMED.The recipient for this payout does not have a PayPal account.A link to sign up for a PayPal account was sent to the recipient. However, if the recipient does not claim this payout within 30 days, the funds are returned to your account.
        //RETURNED.The recipient has not claimed this payout, so the funds have been returned to your account.
        //ONHOLD.This payout request is being reviewed and is on hold.
        //BLOCKED.This payout request has been blocked.
        //REFUNDED.This payout request was refunded.
        //REVERSED.This payout request was reversed.
        private void btnStopTimmer_Click(object sender, EventArgs e)
        {
            this.txtResult.Text = this.txtResult.Text + "\r\n" + "########### stop timmer:" + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") + "\r\n";
            if (TimmerIsStart)
                timer.Stop();
        }

        private void BtnCancelPayout_Click(object sender, EventArgs e)
        {
            var memberViewId = 0;
            var memberId = 0;
            int.TryParse(this.txtMemberViewId.Text, out memberViewId);
            var itemId = this.txtItemId.Text;
            
            if (memberViewId > 0 && string.IsNullOrEmpty(itemId) == false)
            {
                var conn = new SqlConnection(connString);
                var mSql = "select top 1 PartyId from mem.Member where ViewId = " + memberViewId;
                DataSet ds = new DataSet();
                try
                {
                    conn.Open();      //打开数据库  
                    var mSqlAdapter = new SqlDataAdapter(mSql, conn);
                    var mDs = new DataSet();
                    mSqlAdapter.Fill(mDs);
                    if (mDs.Tables.Count == 1)
                    {
                        foreach (DataRow dr in mDs.Tables[0].Rows)
                        {
                           memberId = int.Parse(dr["PartyId"].ToString());
                        }
                    }
                    if(memberId > 0)
                    {
                        //INSUFFICIENT_FUNDS banlance not right
                        var sql = "SELECT top 1 Id, WithdrawLedgerId, PayoutItemId, ExceptionInfo, HasException FROM mem.MemberPaypalPayout where MemberId = " + memberId + " and PayoutItemId = '" + itemId.Replace("'", "") + "' and TransactionStatus in ( 'UNCLAIMED', 'ONHOLD', 'PENDING' ) ";
                        SqlDataAdapter payoutAdp = new SqlDataAdapter(sql, conn);
                        payoutAdp.Fill(ds);
                        this.txtCancelResult.Text = "";
                        var isExecCalcel = "";
                        foreach (DataTable table in ds.Tables)
                        {
                            foreach (DataRow dr in table.Rows)
                            {
                                var id = int.Parse(dr["Id"].ToString());
                                var withdrawId = int.Parse(dr["WithdrawLedgerId"].ToString());
                                var payoutItemId = dr["PayoutItemId"].ToString();
                                var hasException = dr["HasException"].ToString();
                                var ExceptionInfo = dr["ExceptionInfo"].ToString();
                                if (string.IsNullOrEmpty(payoutItemId) == false)
                                {
                                    var checkResult = cancelPayout(payoutItemId);
                                    this.txtCancelResult.Text = checkResult + "\r\n" + this.txtCancelResult.Text;
                                    if (checkResult.IndexOf("Exception->") >= 0)
                                    {
                                        string iSql = "INSERT INTO mem.MemberPaypalPayoutStatus(PayoutId,TransactionStatus,SysStatus,Message,CreatedOn) values(" + id + ", 'Exception', 'Exception', '" + checkResult.Replace("'", "") + "',sysdatetime())";
                                        SqlCommand cmd = new SqlCommand(iSql, conn);
                                        cmd.ExecuteNonQuery();
                                    }
                                    else
                                    {
                                        dynamic checkResp = JsonConvert.DeserializeObject(checkResult);
                                        var transStatus = checkResp["transaction_status"].ToString().Replace("'", "");
                                        isExecCalcel += "Exec Cancel Result->"+ transStatus;
                                        this.txtCancelResult.Text = transStatus + "\r\n" + this.txtCancelResult.Text;
                                        string iSql = "INSERT INTO mem.MemberPaypalPayoutStatus(PayoutId,TransactionStatus,SysStatus,Message,CreatedOn) values(" + id + ", '" + transStatus + "', '" + transStatus + "', '" + checkResult.Replace("'", "") + "',sysdatetime())";
                                        SqlCommand cmd = new SqlCommand(iSql, conn);
                                        cmd.ExecuteNonQuery();
                                        string uPayoutSql = "update mem.MemberPaypalPayout set TransactionStatus = '" + transStatus + "' where Id = " + id;
                                        SqlCommand cmdPout = new SqlCommand(uPayoutSql, conn);
                                        cmdPout.ExecuteNonQuery();
                                        if ("SUCCESS".Equals(transStatus))
                                        {
                                            string uWSql = "update mem.WithdrawLedger set Status = 1, StepPending = 0, StepSuccess = 1, UpdatedOn = sysdatetime()  where Id = " + withdrawId;
                                            SqlCommand cmdW = new SqlCommand(uWSql, conn);
                                            cmdW.ExecuteNonQuery();
                                            this.txtCancelResult.Text = "WithdrawLedger Status = 1, StepPending = 0, StepSuccess = 1" + "\r\n" + this.txtCancelResult.Text;
                                        }
                                        else if ("FAILED".Equals(transStatus) || "RETURNED".Equals(transStatus) || "REVERSED".Equals(transStatus))
                                        {
                                            string uWSql = "update mem.WithdrawLedger set Status = 4, StepPending = 0, StepSuccess = 0, Memo = '" + transStatus + "', UpdatedOn = sysdatetime()  where Id = " + withdrawId;
                                            SqlCommand cmdW = new SqlCommand(uWSql, conn);
                                            cmdW.ExecuteNonQuery();
                                            this.txtCancelResult.Text = "WithdrawLedger set Status = 4, StepPending = 0, StepSuccess = 0" + "\r\n" + this.txtCancelResult.Text;
                                        }
                                        else
                                        {
                                            string uWSql = "update mem.WithdrawLedger  set Memo = '" + transStatus + "', UpdatedOn = sysdatetime()  where Id = " + withdrawId;
                                            SqlCommand cmdW = new SqlCommand(uWSql, conn);
                                            cmdW.ExecuteNonQuery();
                                            this.txtCancelResult.Text = "WithdrawLedger other transaction status:" + transStatus + "\r\n" + this.txtCancelResult.Text;
                                        }
                                    }
                                }
                            }
                        }
                        this.txtCancelResult.Text += isExecCalcel + "\r\n";
                    }
                   
                }
                catch (Exception exe)
                {
                    this.txtCancelResult.Text = exe.Message + "\r\n" + this.txtCancelResult.Text;
                }
                finally
                {
                    if (conn.State == ConnectionState.Open)
                        conn.Close();      //关闭数据库  
                    conn.Dispose();
                }
            }
            else
            {
                this.txtCancelResult.Text += "memberId is not number or itemId is empty" + "\r\n" + this.txtCancelResult.Text;
            }
        }
        private string cancelPayout(string payoutItemId)
        {
            var basicAction = "https://api-m.paypal.com";
            var tokenAction = "/v1/oauth2/token";
            String username = "ASR3Hx4GWZljCwWGU_dkdaKi6MNvIRjX8A8b4r2t-q1d8sT2RkZ_84VDno8b-g2wdrTm3nNBDB8JqkFV";
            String password = "EIEzGYZQHqS7EpwLY1wPVmr9HAHntgqnBR0By4wGvXQSjSUqytNtSCnhJAB2TLDktyz1tY5wDtF77VJG";
            String encoded = System.Convert.ToBase64String(System.Text.Encoding.GetEncoding("ISO-8859-1").GetBytes(username + ":" + password));

            //Form Data
            var formData = "grant_type=client_credentials";
            var encodedFormData = Encoding.ASCII.GetBytes(formData);

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(basicAction + tokenAction);
            request.ContentType = "application/x-www-form-urlencoded";
            request.Method = "POST";
            request.ContentLength = encodedFormData.Length;
            request.Headers.Add("Authorization", "Basic " + encoded);
            request.PreAuthenticate = true;

            using (var stream = request.GetRequestStream())
            {
                stream.Write(encodedFormData, 0, encodedFormData.Length);
            }

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
            dynamic resp = JsonConvert.DeserializeObject(responseString);
            var access_token = resp["access_token"];
            var token_type = resp["token_type"];
            var auth = token_type.ToString() + " " + access_token.ToString();
            var action = "https://api.paypal.com/v1/payments/payouts-item/" + payoutItemId + "/cancel";
            HttpWebRequest itemReq = (HttpWebRequest)HttpWebRequest.Create(action);
            itemReq.Method = "POST";
            itemReq.Headers.Add("Authorization", auth);
            itemReq.ContentType = "application/json";
            itemReq.Method = "POST";
            itemReq.Accept = "application/json";
            var itemResult = "";
            try
            {
                using (WebResponse wr = itemReq.GetResponse())
                {
                    //在这里对接收到的页面内容进行处理 
                    using (Stream stream = wr.GetResponseStream())
                    {
                        StreamReader reader = new StreamReader(stream, Encoding.UTF8);
                        itemResult = reader.ReadToEnd();
                        return itemResult;
                    }
                }
            }
            catch (WebException ex)
            {
                using (WebResponse exresp = ex.Response)
                {
                    using (Stream data = exresp.GetResponseStream())
                    {
                        StreamReader sr = new StreamReader(data);
                        var info = sr.ReadToEnd();
                        return "Exception-> " + info;
                    }
                }
            }
        }
    }
}
