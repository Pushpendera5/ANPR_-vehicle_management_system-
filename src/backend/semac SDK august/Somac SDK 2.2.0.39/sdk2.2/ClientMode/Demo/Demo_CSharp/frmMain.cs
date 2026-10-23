using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SemacV14;
using SemacV14.Entity ;
using SemacV14.Service;
using SomeControls;

namespace Demo_CSharp
{
  
    public partial class frmMain : Form
    {
 
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
 
        }        
         

        //Add Message
        private void AddMessage(ListViewItem item) { 
            lock (this .lsvMessage ){
                if (lsvMessage.Items.Count >= 200) {
                    lsvMessage.Items.RemoveAt(lsvMessage.Items.Count - 1);
                }
                lsvMessage.Items.Insert (0,item);            
            }        
        }

         

        //Send Button
        private void btnSend_Click(object sender, EventArgs e)
        {
            SemacV14.Define.CommandType cmd = this.GetCommand();
            if (cmd <= 0) return;
             try
            {
                string  sIP = txtTerminalIPAddress.Text.Trim();
                int iPort  =Convert.ToInt32(txtTerminalPort.Text);
                int iTerminalID  = Convert.ToInt32(txtTerminalID.Text);

                iCommand ctr =(iCommand )this.pnlControlHolder.Controls[0];
                SemacV14.Service.ExecuteArgz Ea = ctr.GetExecuteArgz(iTerminalID, sIP,iPort);
                if (Ea == null) return;
                SomeControls.Func.currentIP = sIP;
                SomeControls.Func.currentPort = iPort;
                SomeControls.Func.currentTid = iTerminalID;

                SemacV14.TCPClient .ExecuteMan act = new  SemacV14.TCPClient.ExecuteMan(Ea);
                switch (cmd) { 
                    case Define.CommandType.RetrievingAllEntryExitLog:
                    case Define.CommandType.RetrievingAllLatestLogsOnTheSEMAC:
                    case  Define.CommandType.RetrievingAllNoneRetrievedLogsOnTheSEMAC:
                    case  Define.CommandType.RetrievingTheOldestNoneRetrievedLogsOnTheSEMAC:
                        act .TimeoutMinisecond = 10 * 60 * 1000  ;  //those cmd may need more time,but in default , timeout checking was 10 seconds.
                        break ;
                    default :
                        //10 seconds
                        break;
                }

                //add one item
                ListViewItem item = new ListViewItem(DateTime.Now.ToString("T"));
                item.SubItems.Add(cmd.ToString());
                item.SubItems.Add("Send request.");
                this.AddMessage(item);
                 
                 //execute
                Ea = act.SendAndReceive();
                this.HandleEntity(Ea);
                 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        //Common Callback Function
        private void HandleEntity(SemacV14.Service.ExecuteArgz Ea) {
            try
            {
                ListViewItem item = new ListViewItem(DateTime.Now.ToString("T"));
                item.SubItems.Add(Ea.CommandType.ToString());
                switch (Ea.IsCompleted ){
                    case true:
                        if (!(Ea.CallbackEntity == null))
                        {
                            item .SubItems .Add ("Success." + Ea .CallbackEntity .ToMyString );
                        }
                        else {
                            if (!(Ea.EntityList == null)) { 
                                    item.SubItems.Add("Success.Amount:" + Ea.EntityList .Count .ToString ());                             
                            }
                        }
                        break;  
                    case false:
                        item.SubItems .Add (Ea.ErrorMessage );
                        break;
                }
                this.AddMessage (item);
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }

      

        //Get CommandType
        private SemacV14.Define.CommandType GetCommand() {
            if (this.cmbCommandList.SelectedIndex < 0) {
                MessageBox.Show("Please select one command!");
                this.cmbCommandList.Focus(); return Define.CommandType.Unknown;
            }
            string strCMD = this.cmbCommandList.SelectedItem.ToString();
            strCMD = strCMD.Substring(2, 2);
            int intCMD = Convert.ToInt32(strCMD,16);
            return (SemacV14.Define.CommandType)intCMD;
        }

        private void cmbCommandList_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.pnlControlHolder.Controls.Clear();
            if (this.cmbCommandList.SelectedIndex < 0)
            {
                MessageBox.Show("Please select one command!");
                this.cmbCommandList.Focus(); return;
            }
            string strCMD = this.cmbCommandList.SelectedItem.ToString();
            iCommand ctr = SomeControls.GetIControl.GetControl(strCMD);             
            if (!(ctr ==null)){
                    Control c = (Control )ctr ;
                    c.Dock = DockStyle .Fill ;
                    this.pnlControlHolder .Controls .Add (c );
            }
        }

        //Clear Message
        private void btnClearMessage_Click(object sender, EventArgs e)
        {
            try
            {
                lock (this.lsvMessage) {
                    this.lsvMessage.Items.Clear();
                }
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }





        //Some other examples here
  #region  Examples        
        
        //eg,handler Get All Entrylog
        private void HandleGetAllEntryLog(SemacV14.Service.ExecuteArgz Ea)
        {
            try
            {
                switch (Ea.IsCompleted)
                {
                    case true:                             
                        int i;
                        for (i = 0; i < Ea.EntityList.Count; i++)
                        {
                            SemacV14.Entity.DoorLogEntity log = (SemacV14.Entity.DoorLogEntity)Ea.EntityList[i];// each log entity
                            //MessageBox.Show(log.EntryDate.ToString());                                
                            //Do something here
                        }
                        break;
                    case false:
                        MessageBox .Show (Ea.ErrorMessage);
                        break;
                }                  
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private string ip = "192.168.0.10";   //terminal ipaddress
        private int port = 2000;              //terminal port
        private int TerminalId = 1;  //TerminalID,Get Terminalid here...

        //eg,add one user
        private void AddUser()
        {           
            SemacV14.Request.RegisterModifyUserDataRequest Re = new SemacV14.Request.RegisterModifyUserDataRequest(TerminalId );
            Re.UserID = 1234;  //UserID
            Re.UserName = "Hello World";   //Username
            Re.CardNo = "12345678";      //CardNo
            Re.EmployeeID = "emp001";
            // Other Para like above,skip now
            
            SemacV14.Service.ExecuteArgz Ea = new SemacV14.Service.ExecuteArgz(Re,ip,port);

            //Execute 
            SemacV14.TCPClient.ExecuteMan man = new SemacV14.TCPClient.ExecuteMan(Ea);
            Ea = man.SendAndReceive(); //  'Send command,and return result

            // check the result
            if (Ea.IsCompleted == true)
            {
                MessageBox .Show ("Success");          //Succeed
            }else{
                MessageBox .Show (Ea .ErrorMessage );  // Failed
            }   

            //Done
        }

        //eg,get one user from a terminal
        private void GetOneUser() {
            UInt32 UserID = 1234;  //say,UserID is 1234
            SemacV14.Request.GetUserDataRequest  Re = new SemacV14.Request.GetUserDataRequest (TerminalId,UserID);  
            SemacV14.Service.ExecuteArgz Ea = new SemacV14.Service.ExecuteArgz(Re,ip,port);

            //Execute 
            SemacV14.TCPClient.ExecuteMan man = new SemacV14.TCPClient.ExecuteMan(Ea);
            Ea = man.SendAndReceive(); //  'Send command,and return result

            // check the result
            if (Ea.IsCompleted == true)
            {
                SemacV14.Entity.GetUserDataEntity En = (SemacV14.Entity.GetUserDataEntity)Ea.CallbackEntity;
                MessageBox.Show(En.UserName);
                //MessageBox.Show(En.CardNo );                          
            }
            else
            {
                MessageBox.Show(Ea.ErrorMessage);  // Failed
            }

            //Done        
        }

        //delete one user
        void deleteUser(UInt32 userId)
        {
            SemacV14.Request.UserDeletionRequest  Re = new SemacV14.Request.UserDeletionRequest (TerminalId,userId);
            SemacV14.Service.ExecuteArgz Ea = new SemacV14.Service.ExecuteArgz(Re,ip,port);
            //Execute 
            SemacV14.TCPClient.ExecuteMan man = new SemacV14.TCPClient.ExecuteMan (Ea);
            Ea = man.SendAndReceive(); //Send command,and return result
            // check the result
            if (Ea.IsCompleted == true)
            {
                MessageBox.Show("Success");                        
            }
            else
            {
                MessageBox.Show(Ea.ErrorMessage);  // Failed
            }
        }

        //clear all users
        void deleteAllUsers()
        {
             //Execute 
            SemacV14.Request.CommonRequest Re = new SemacV14.Request.CommonRequest( TerminalId,SemacV14.Define.CommandType.AllUsersDeletion);
            SemacV14.Service.ExecuteArgz Ea = new SemacV14.Service.ExecuteArgz(Re, ip, port);
            SemacV14.TCPClient.ExecuteMan man = new SemacV14.TCPClient.ExecuteMan (Ea);
            Ea = man.SendAndReceive(); //Send command,and return result
            // check the result
            if (Ea.IsCompleted == true)
            {
                MessageBox.Show("Success");                        
            }
            else
            {
                MessageBox.Show(Ea.ErrorMessage);  // Failed
            }     
        }



        //eg,change terminal IP
        private void ChangeIP()
        {
            //step 1:
            SemacV14.Request.ConfigureSystemParameterRequest  Re = new SemacV14.Request.ConfigureSystemParameterRequest (TerminalId, SemacV14.Request.ConfigureSystemParameterRequest.ParameterType.SEMACIPAddress);
            Re.Value = "192.168.1.101";  //Set a new IPV4 address

            SemacV14.Service.ExecuteArgz Ea = new SemacV14.Service.ExecuteArgz( Re,ip,port);

            //Execute 
            SemacV14.TCPClient.ExecuteMan man = new  SemacV14.TCPClient.ExecuteMan(Ea);
            Ea = man.SendAndReceive(); //  'Send command,and return result

            // check the result
            if (Ea.IsCompleted == true)
            {
                MessageBox.Show("Success");          //Succeed
            }
            else
            {
                MessageBox.Show(Ea.ErrorMessage);  // Failed
            }

            //step 2:
            //To make it saved,you need send another command as bellow:
            Re = new SemacV14.Request.ConfigureSystemParameterRequest(TerminalId, SemacV14.Request.ConfigureSystemParameterRequest.ParameterType.SaveConfiguration);  //to save 
            Re.Value = string.Empty;
            //Other steps are the same as step 1,skipped here. And after this command,the terminal will reboot automatically.   
      
            //Done
        }

  #endregion
    }
}