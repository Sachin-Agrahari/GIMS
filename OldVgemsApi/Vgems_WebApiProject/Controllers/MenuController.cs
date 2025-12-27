using CommonLogic;
using DataAccess;
using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Vgems_WebApi.Controllers
{
    public class MenuController : ApiController
    {
        [HttpGet]
        [Route("api/Menu/GetMenuList")]
        public List<EntityClass.ol_tblmainmenu> GetMenuList(string UserName = "Developer")
        {
            MenuData objMenu = new MenuData();
            return objMenu.GetMenuList("Developer");

        }

        [HttpGet]
        [Route("api/Menu/Style_links")]
        public List<ol_Style_links> Style_links()
        {
            Style_Links objMenu = new Style_Links();
            return objMenu.GetStyle_links();

        }

    }
}
