using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u23704404_HW03.Models
{
    public class HomePageModel
    {
        //Entities 
        public IPagedList<customer> customers { get; set; }
        public IPagedList<product> products { get; set; }
        public IPagedList<staff> staffs { get; set;}
        public List<store> stores { get; set; }
        //filtering for searching
        public int? SelectBrandId { get; set; }
        public int? SelectCategoryId { get; set;}

        //items in dropdown
        public IEnumerable<brand> brands { get; set; }
        public IEnumerable<category> categories { get; set; }
    }
}