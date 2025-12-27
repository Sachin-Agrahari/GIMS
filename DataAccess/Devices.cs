using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class Devices
    {
        RichaERPDataContext rep = new RichaERPDataContext();
        public tblDeviceInfo AddUpdateDevice(tblDeviceInfo _tblDeviceInfo)
        {
            tblDeviceInfo objDevice = new tblDeviceInfo();
            int id = 0;
            try
            {
                using (var _context = new RichaERPDataContext())
                {
                    var devdata = _context.tblDeviceInfos.Where(x => x.Device_UniqueID == _tblDeviceInfo.Device_UniqueID);
                    if (devdata.Count() > 0)
                    {
             
                        foreach (tblDeviceInfo ord in devdata)
                        {
                            ord.Device_MacAddress = _tblDeviceInfo.Device_MacAddress;
                            ord.Device_LastUse = DateTime.Now;
                            ord.Device_IP_NO = _tblDeviceInfo.Device_IP_NO;
                            ord.Device_Unit = _tblDeviceInfo.Device_Unit;
                            ord.Device_Floor = _tblDeviceInfo.Device_Floor;
                            ord.Device_User = _tblDeviceInfo.Device_User;
                            ord.Soft_Api = _tblDeviceInfo.Soft_Api;
                            ord.Soft_Version = _tblDeviceInfo.Soft_Version;
                            ord.AppName = _tblDeviceInfo.AppName;
                            _context.SubmitChanges();
                        }

                    }
                    else
                    {
                        _context.tblDeviceInfos.InsertOnSubmit(_tblDeviceInfo);
                        _context.SubmitChanges();
                    }
            
                    objDevice = _context.tblDeviceInfos.Where(x => x.Device_UniqueID == _tblDeviceInfo.Device_UniqueID).First();

                }
            }
            catch { }
             

            return objDevice;
        }
    }
}
