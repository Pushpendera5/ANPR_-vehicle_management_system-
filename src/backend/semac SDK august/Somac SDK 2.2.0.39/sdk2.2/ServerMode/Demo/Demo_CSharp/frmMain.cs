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

        public delegate void TerminalConnectHandler(SemacV14.Entity.TerminalEntity En);
        public delegate void ExecuteHandler(SemacV14.Service.ExecuteArgz Ea);
        public delegate void DoorStatusHandler(SemacV14.Entity.DoorStatusEntity En);

        //Terminal Table
        private DataTable TerminalTable = null;


        public frmMain()
        {
            InitializeComponent();
            ini(); 
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            BeginListen();
        }

        private void ini()
        {
            //Terminal List
            this.TerminalTable = new DataTable();
            string[] cols = new string[] {
		        "ChannelID",
		        "Status",
		        "TerminalID",
		        "IPAddress",
		        "MacAddress",
		        "SerialNo",
		        "ModelName",
		        "FirmwareVersion"
		    };
            foreach (string s in cols)
            {
                DataColumn col = new DataColumn();
                col.ColumnName = s;
                this.TerminalTable.Columns.Add(col);
            }
            this.dgv_Terminal.DataSource = this.TerminalTable;
        }

        private void BeginListen()
        {

            //Connected
            SemacV14.Service.CurrentService.OnConnected  += this.OnConnected;
            //DisConnected
            SemacV14.Service.CurrentService.OnDisconnected += this.OnDisconnected;     
            //Start TCP Listen
            SemacV14.Service.CurrentService.StartListen(Convert .ToUInt16 (2000));    //eg:listen Port 2000  
    
            ////Start TCP Listen with error handler
            //SemacV14.Service.CurrentService.StartListen("0.0.0.0",Convert .ToUInt16 (2000),new Define.ErrorHandler(this.HandleListenError));    //eg:listen Port 2000  
         
            //Realtime Entrylog Transaction
            SemacV14.Service.CurrentService.OnRealtimeTransaction += this.HandleRealtime;
            //IP Camera Captured in JPEG
            SemacV14.Service.CurrentService.OnIPCameraCapturedInJpeg += this.HandleIPCameraCaptured;
           //Door status changed
            SemacV14.Service.CurrentService.OnDoorStatusChanged  += this.HandleDoorStatusChanged ;
            //off line Transaction
            SemacV14.Service.CurrentService.OffLineLogTransaction  += this.HandleRealtime; // same handle with RealtimeTransaction
            //terminal system log
            SemacV14.Service.CurrentService.TerminalSystemLog += this.HandleTerminalSysLog;

        }

        //error handler
        private void HandleListenError(Exception ex) { 
            
        }

        //OnConnected
        private void OnConnected(SemacV14 .Entity .TerminalEntity En) {
            if (this.InvokeRequired == true)
            {
                BeginInvoke(new TerminalConnectHandler(OnConnected), En);
            }
            else {
                lock (this.TerminalTable) { 
                    DataRow row = this.TerminalTable.NewRow();
                    row["ChannelID"] = En.ChannelID;            //Connection ID
                    row["Status"] = En.Status ;                 //On Line status
                    row["TerminalID"] = En.TerminalID.ToString(); //TerminalID
                    row["IPAddress"] = En.IPAddress;            //IP Address
                    row["MacAddress"] = En.MacAddress;         //MAC Address
                    row["SerialNo"] = En.SerialNo;            //Serial No.
                    row["ModelName"] = En.ModelName;          //Model Name
                    row["FirmwareVersion"] = En.FirmwareVersion;        //Firmware Version
                    
                    this.TerminalTable.Rows.Add(row);                                    
                }

                ListViewItem item = new ListViewItem(System .DateTime .Now .ToString ("T"));
                item.SubItems.Add("Connected");
                item.SubItems.Add(En.ToMyString);
                AddMessage(item);
            }        
        }

        //OnDisconnected
        private void OnDisconnected(SemacV14.Entity.TerminalEntity En) {        
            if (this.InvokeRequired)
            {
                BeginInvoke(new TerminalConnectHandler(OnDisconnected), En);
            }
            else {
                lock (TerminalTable) {
                    foreach (DataRow row in TerminalTable.Rows) {
                        if (row["ChannelID"].ToString () == En.ChannelID) {
                            TerminalTable.Rows.Remove(row);
                            break ;
                        }
                    }
                }
                //Message
                ListViewItem item = new ListViewItem(System.DateTime.Now.ToString("T"));
                item.SubItems.Add("DisConnected");
                item.SubItems.Add(En.ToMyString );
                AddMessage(item);     
            }   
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

        //Realtime entry log
        private void HandleRealtime(SemacV14 .Service .ExecuteArgz Ea) {
            try
            {
                if (this.InvokeRequired)
                {
                    BeginInvoke(new ExecuteHandler(this.HandleRealtime), Ea);
                }
                else {
                    if (!(Ea.EntityList == null)) {
                        foreach (SemacV14.Entity.DoorLogEntity En in Ea.EntityList) {
                            ListViewItem item = new ListViewItem(System.DateTime.Now.ToString("T"));
                            item.SubItems.Add(Ea.CommandType.ToString());
                            item.SubItems.Add(En.ToMyString);
                            this.AddMessage(item);           
                  
                            ////Only for test here
                            //ListViewItem item2 = new ListViewItem(System.DateTime.Now.ToString("T"));
                            //SemacV14.Entity.DoorLogEntity Log = (SemacV14.Entity.DoorLogEntity)En;
                            //item2.SubItems.Add("Function Key");
                            //item2.SubItems.Add("FunctionKey:" + Log .FunctionKey  + ",FkeyID:"  +  Log.FunctionKeyInt32 .ToString ());                            
                            //this.AddMessage(item2);   
                        }                
                    }            
                }      
            }
            catch (Exception ee){
                MessageBox.Show(ee.Message);            
            }  
        }

        //IP Camera Captured in JPEG
        private void HandleIPCameraCaptured(SemacV14.Service.ExecuteArgz Ea) {
            try
            {
                if (this.InvokeRequired)
                {
                    BeginInvoke(new ExecuteHandler(this.HandleIPCameraCaptured), Ea);
                }
                else {
                    ListViewItem item = new ListViewItem(DateTime.Now.ToString("T"));
                    item.SubItems.Add(Ea.CommandType.ToString());
                    if (Ea.IsCompleted == true)
                    {
                        if (!(Ea.CallbackEntity == null))
                        {
                            item.SubItems.Add(Ea.CallbackEntity.ToMyString);
                            SemacV14.Entity.IPCameraCapturedInJPEGEntity En = (SemacV14.Entity.IPCameraCapturedInJPEGEntity)Ea.CallbackEntity;
                            this.picCapturedImage.Image = (System.Drawing.Image)En.CapturedImage.Clone();
                            if (this.spl_LeftRight_Top.Panel1Collapsed == true)
                            {
                                this.spl_LeftRight_Top.Panel1Collapsed = false;
                            }
                        }
                    }
                    else {
                        item.SubItems.Add(Ea.ErrorMessage);
                    }
                    this.AddMessage(item);
                }
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }

        //Door Status Changed
        private void HandleDoorStatusChanged(SemacV14.Entity .DoorStatusEntity  En)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    BeginInvoke(new  DoorStatusHandler (this.HandleDoorStatusChanged ), En);
                }
                else {
                    ListViewItem item = new ListViewItem(DateTime.Now.ToString("T"));
                    item.SubItems.Add("DoorStatusChanged");
                    item.SubItems.Add(En.ToMyString);
                    this.AddMessage(item);
                   // En.DoorNo 
                   //En.TerminalID 
                   //En.SecurityStatus 
                   //En.DoorSensorStatus 
                }
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }

        // terminal system log
        private void HandleTerminalSysLog(SemacV14 .Service .ExecuteArgz Ea) {
            try
            {
                if (this.InvokeRequired)
                {
                    BeginInvoke(new ExecuteHandler(this.HandleTerminalSysLog), Ea);
                }
                else {
                    if (!(Ea.CallbackEntity == null)) {
                        SemacV14.Entity.SysLogEntity En=(SemacV14.Entity.SysLogEntity)Ea.CallbackEntity;
                        ListViewItem item = new ListViewItem(System.DateTime.Now.ToString("T"));
                        item.SubItems.Add(Ea.CommandType.ToString());
                        item.SubItems.Add(En.ToMyString);
                        this.AddMessage(item);
                        //eg
                        if (En.LogFormat == 1) { //user related
                            SemacV14.Entity.SysLogEntity.UserDetail us = (SemacV14.Entity.SysLogEntity.UserDetail)En.DetailEntity;
                            uint userid = us.UserID;
                            switch (us.FromWhere) { 
                                case SysLogEntity.UserDetail.WhereType.Machine:
                                case SysLogEntity.UserDetail.WhereType.Menu:
                                case SysLogEntity.UserDetail.WhereType.Web:
                                    switch (us.Action) { 
                                        case SysLogEntity.UserDetail.ActionType.Delete:
                                            //do something or not
                                            break;
                                        case SysLogEntity.UserDetail.ActionType.Register:
                                            //do something or not
                                            break;
                                    }
                                    break;
                                case SysLogEntity.UserDetail.WhereType.Software:
                                    //do something or not
                                    break;
                            }
                        }
                       
                    }            
                }      
            }
            catch (Exception ee){
                MessageBox.Show(ee.Message);            
            }  
        }

        

        //Send Button
        private void btnSend_Click(object sender, EventArgs e)
        {
            SemacV14.Define.CommandType cmd = this.GetCommand();
            if (cmd <= 0) return;
            if (this.dgv_Terminal.SelectedRows.Count < 1) {
                MessageBox.Show("Please select one Terminal!");
                this.dgv_Terminal.Focus(); return;
            }
            try
            {
                string ChannelID = this.dgv_Terminal.SelectedRows[0].Cells["ChannelIDColumn"].Value.ToString();
                int TerminalID =Convert .ToInt32 ( this.dgv_Terminal.SelectedRows[0].Cells["TerminalIDColumn"].Value) ;

                iCommand ctr =(iCommand )this.pnlControlHolder.Controls[0];
                SemacV14.Service.ExecuteArgz Ea = ctr.GetExecuteArgz(TerminalID, ChannelID);
                if (Ea == null) return;
                SemacV14.Service.Actor act = new Actor(Ea);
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

                //Two ways to send command and  get the return data.You may use one of them.
                //First one,async
                act.OnEntityDataArrival += this.HandleEntity;
                act.Send();

                //second one,sync
                //Ea = act.SendAndReceive();
                //this.HandleEntity(Ea);
                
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
                if (this.InvokeRequired ==true ){
                    BeginInvoke(new ExecuteHandler(this.HandleEntity ), Ea);
                }else {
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
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }


        //eg,handler Get All Entrylog
        private void HandleGetAllEntryLog(SemacV14.Service.ExecuteArgz Ea)
        {
            try
            {
                if (this.InvokeRequired == true)
                {
                    BeginInvoke(new ExecuteHandler(this.HandleEntity), Ea);
                }
                else
                {
                    switch (Ea.IsCompleted)
                    {
                        case true:                             
                            int i;
                            for (i = 0; i < Ea.EntityList.Count; i++)
                            {
                                SemacV14.Entity.DoorLogEntity log = (SemacV14.Entity.DoorLogEntity)Ea.EntityList[i];//Ã¿±Ê¼ÇÂ¼
                                //MessageBox.Show(log.EntryDate.ToString());                                
                                //Do something here
                            }
                            break;
                        case false:
                            MessageBox .Show (Ea.ErrorMessage);
                            break;
                    }                  
                }
            }
            catch (Exception ex)
            {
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

        //Hide Image
        private void picCapturedImage_DoubleClick(object sender, EventArgs e)
        {            
            this.picCapturedImage.Image = null;
            this.spl_LeftRight_Top.Panel1Collapsed = true;
        }



        //Some other examples here
  #region  Examples        
        
        //eg,add one user
        private void AddUser()
        {
            int TerminalId = 1;  //TerminalID,Get Terminalid here...
            SemacV14.Request.RegisterModifyUserDataRequest Re = new SemacV14.Request.RegisterModifyUserDataRequest(TerminalId );
            Re.UserID = 1234;  //UserID
            Re.UserName = "Hello World";   //Username
            Re.CardNo = "12345678";      //CardNo
            Re.EmployeeID = "emp001";
            // Other Para like above,skip now

            string ChannelID = "xxxxxx";  //Connection ID,Get ChannelID here
            SemacV14.Service.ExecuteArgz Ea = new SemacV14.Service.ExecuteArgz(ChannelID , Re);

            //Execute 
            SemacV14.Service.Actor Wrk = new Actor(Ea);
            Ea = Wrk.SendAndReceive(); //  'Send command,and return result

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
            int TerminalId = 1;  //TerminalID,Get Terminalid here...
            UInt32 UserID = 1234;  //say,UserID is 1234
            SemacV14.Request.GetUserDataRequest  Re = new SemacV14.Request.GetUserDataRequest (TerminalId,UserID);
  
            string ChannelID = "xxxxxx";  //Connection ID,Get ChannelID here
            SemacV14.Service.ExecuteArgz Ea = new SemacV14.Service.ExecuteArgz(ChannelID, Re);

            //Execute 
            SemacV14.Service.Actor Wrk = new Actor(Ea);
            Ea = Wrk.SendAndReceive(); //  'Send command,and return result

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

        //eg,change terminal IP
        private void ChangeIP()
        {
            //step 1:
            int TerminalId = 1;  //TerminalID,Get Terminalid here...
            SemacV14.Request.ConfigureSystemParameterRequest  Re = new SemacV14.Request.ConfigureSystemParameterRequest (TerminalId, SemacV14.Request.ConfigureSystemParameterRequest.ParameterType.SEMACIPAddress);
            Re.Value = "192.168.1.101";  //Set a new IPV4 address

            string ChannelID = "xxxxxx";  //Connection ID,Get ChannelID here
            SemacV14.Service.ExecuteArgz Ea = new SemacV14.Service.ExecuteArgz(ChannelID, Re);

            //Execute 
            SemacV14.Service.Actor Wrk = new Actor(Ea);
            Ea = Wrk.SendAndReceive(); //  'Send command,and return result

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