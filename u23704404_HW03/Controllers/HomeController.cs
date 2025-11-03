using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PagedList;
using PagedList.Mvc;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using u23704404_HW03.Models;
using static System.Data.Entity.Infrastructure.Design.Executor;
using Document = iTextSharp.text.Document;
using FontFactory = iTextSharp.text.FontFactory;
using PageSize = iTextSharp.text.PageSize;
using Paragraph = iTextSharp.text.Paragraph;


namespace u23704404_HW03.Controllers
{
    public class HomeController : Controller
    {
        //dbcontext
        private BikeStoresEntities db = new BikeStoresEntities();
        private string ArchivePath
        {
            get
            {
                var path = Server.MapPath("~/DocumentArchive");
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);
                return path;
            }
        }

        public async Task<ActionResult> maintainView()
        {
            int staffPageCount = 5;
            int customerPageCount = 5;
            int productPageCount = 10;

            // Get data asynchronously
            var staffs = db.staffs
                .Include(s => s.store)
                .Include(s => s.staff1)
                .OrderBy(s => s.staff_id);

            var customers = db.customers
                .OrderBy(c => c.customer_id);

            var products = db.products
                .Include(p => p.brand)
                .Include(p => p.category)
                .OrderBy(p => p.product_id);

            var model = new HomePageModel
            {
                staffs = staffs.ToPagedList(1, staffPageCount),
                customers = customers.ToPagedList(1, customerPageCount),
                products = products.ToPagedList(1, productPageCount),
                brands = await db.brands.OrderBy(b => b.brand_name).ToListAsync(),
                categories = await db.categories.OrderBy(c => c.category_name).ToListAsync(),
                stores = await db.stores.ToListAsync()
            };

            // Populate dropdowns for staff creation/editing
            ViewBag.Stores = new SelectList(await db.stores.ToListAsync(), "store_Id", "store_name");
            ViewBag.Staffs = new SelectList(await db.staffs.ToListAsync(), "staff_Id", "first_name", "last_name");

            return View(model);
        }


        public async Task<ActionResult> Index(int? staffPage, int? customerPage, int? productPage,
            int? brandId, int? categoryId)
        {
            int pageSize = 5;
            //number of items for each page
            int staffPageCount = 5;
            int customerPageCount = 5;
            int productPageCount = 10;

            //starting page number
            int staffPageNr = staffPage ?? 1;
            int customerPageNr = customerPage ?? 1;
            int productPageNr = productPage ?? 1;

            //retriev staff with related data using: 
            var staffs = db.staffs
                .Include(s => s.store)
                .Include(s => s.staff1)
                .OrderBy(s => s.staff_id);
            //.ToPagedList(staffPageNr, staffPageCount);

            //Retrieve customers
            var customers = db.customers
                .OrderBy(c => c.customer_id);
            //.ToPagedList(customerPageNr, customerPageCount);

            //filtering products 
            var products = db.products
                 .Include(p => p.brand)
                 .Include(p => p.category)
                 .OrderBy(p => p.product_id)
                 .AsQueryable();


            //filters
            if (brandId.HasValue)
            {
                products = products.Where(p => p.brand_id == brandId);
            }

            if (categoryId.HasValue)
            {
                products = products.Where(p => p.category_id == categoryId);
            }

            var viewModel = new HomePageModel
            {
                staffs = staffs.ToPagedList(staffPageNr, staffPageCount),
                customers = customers.ToPagedList(customerPageNr, customerPageCount),
                products = products.ToPagedList(productPageNr, productPageCount),
                SelectBrandId = brandId,
                SelectCategoryId = categoryId,
                brands = await db.brands.OrderBy(b => b.brand_name).ToListAsync(),
                categories = await db.categories.OrderBy(c => c.category_name).ToListAsync()
            };

            //Populate dropdowm lists
            ViewBag.Stores = new SelectList(await db.stores.ToListAsync(), "store_Id", "store_name");
            ViewBag.Staffs = new SelectList(await db.staffs.ToListAsync(), "staff_Id", "first_name", "last_name");

            return View(viewModel);
        }

        public async Task<ActionResult> CreateStaff()
        {
            ViewBag.store_id = new SelectList(await db.stores.ToListAsync(), "store_Id", "store_name");
            ViewBag.staff_id = new SelectList(await db.staffs.ToListAsync(), "staff_Id", "first_name", "last_name");
            return PartialView("CreateStaff", new staff());
        }


        //Create Staff
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateStaff(staff staff, int staffPage, int customerPage, int productPage,
            int brandId, int categoryId)
        {
            if (ModelState.IsValid)
            {
                db.staffs.Add(staff);
                await db.SaveChangesAsync();

                //error/success messaging
                TempData["SuccessMessage"] = "Staff memeber created!";
                return RedirectToAction("Index", new { staffPage, customerPage, productPage, brandId, categoryId });
            }
            TempData["ErrorMessage"] = "Staff memeber not created :( ";
            return RedirectToAction("Index", new { staffPage, customerPage, productPage, brandId, categoryId });
        }

        //update staff
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateStaff(int staff_id, string first_name, string last_name, string email, string phone, int? store_id, byte? active)
        {
            try
            {
                var staff = await db.staffs.FindAsync(staff_id);
                if (staff != null)
                {
                    staff.first_name = first_name;
                    staff.last_name = last_name;
                    staff.email = email;
                    staff.phone = phone;
                    if (store_id.HasValue) staff.store_id = store_id.Value;
                    if (active.HasValue) staff.active = active.Value;

                    db.Entry(staff).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Staff updated successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Staff not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error updating staff: " + ex.Message;
            }
            return RedirectToAction("maintainView");
        }

        //delete staff
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteStaff(int staff_id)
        {
            try
            {
                var staff = await db.staffs.FindAsync(staff_id);
                if (staff != null)
                {
                    db.staffs.Remove(staff);
                    await db.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Staff deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Staff not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error deleting staff: " + ex.Message;
            }
            return RedirectToAction("maintainView");
        }


        //create customer
        public ActionResult CreateCustomer()
        {
            return PartialView("CreateCustomer", new customer());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateCustomer(customer customer, int staffPage, int customerPage, int productPage,
           int brandId, int categoryId)
        {
            if (ModelState.IsValid)
            {
                db.customers.Add(customer);
                await db.SaveChangesAsync();

                //error/success messaging
                TempData["SuccessMessage"] = "Customer created!";
                return RedirectToAction("Index", new { staffPage, customerPage, productPage, brandId, categoryId });
            }
            TempData["ErrorMessage"] = "Customer not created :( ";
            return RedirectToAction("Index", new { staffPage, customerPage, productPage, brandId, categoryId });
        }

        //update customer
        
[HttpPost]
[ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateCustomer(int customer_id, string first_name, string last_name, string email, string phone, string street, string city, string state, string zip_code)
        {
            try
            {
                var customer = await db.customers.FindAsync(customer_id);
                if (customer != null)
                {
                    customer.first_name = first_name;
                    customer.last_name = last_name;
                    customer.email = email;
                    customer.phone = phone;
                    customer.street = street;
                    customer.city = city;
                    customer.state = state;
                    customer.zip_code = zip_code;

                    db.Entry(customer).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Customer updated successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Customer not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error updating customer: " + ex.Message;
            }
            return RedirectToAction("maintainView");
        }

        //delete customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteCustomer(int customer_id)
        {
            try
            {
                var customer = await db.customers.FindAsync(customer_id);
                if (customer != null)
                {
                    db.customers.Remove(customer);
                    await db.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Customer deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Customer not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error deleting customer: " + ex.Message;
            }
            return RedirectToAction("maintainView");
        }

        //update product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateProduct(int product_id, string product_name, int brand_id, int category_id, short model_year, decimal list_price)
        {
            try
            {
                var product = await db.products.FindAsync(product_id);
                if (product != null)
                {
                    product.product_name = product_name;
                    product.brand_id = brand_id;
                    product.category_id = category_id;
                    product.model_year = model_year;
                    product.list_price = list_price;

                    db.Entry(product).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Product updated successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Product not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error updating product: " + ex.Message;
            }
            return RedirectToAction("maintainView");
        }

        //delete product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteProduct(int product_id)
        {
            try
            {
                var product = await db.products.FindAsync(product_id);
                if (product != null)
                {
                    db.products.Remove(product);
                    await db.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Product deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Product not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error deleting product: " + ex.Message;
            }
            return RedirectToAction("maintainView");
        }



        public async Task<ActionResult> Reports(string reportType = "sales")
        {
            var model = new ReportViewModel
            {
                ReportType = reportType,
                ArchiveFiles = GetArchiveFiles()
            };

            switch (reportType)
            {
                case "sales":
                    model.ReportData = await GenerateSalesReport();
                    model.ChartData = await GetSalesChartData();
                    break;
                case "popular":
                    model.ReportData = await GeneratePopularProductsReport();
                    model.ChartData = await GetPopularProductsChartData();
                    break;
                case "customerRanking":
                    model.ReportData = await GenerateCustomerRankingReport();
                    model.ChartData = await GetCustomerRankingChartData();
                    break;
                case "staffRanking":
                    model.ReportData = await GenerateStaffRankingReport();
                    model.ChartData = await GetStaffRankingChartData();
                    break;
                case "storeRanking":
                    model.ReportData = await GenerateStoreRankingReport();
                    model.ChartData = await GetStoreRankingChartData();
                    break;
            }

            ViewBag.ReportTypes = new SelectList(new[]
            {
                new { Value = "sales", Text = "Current Sales Report" },
                new { Value = "popular", Text = "Popular Products Report" },
                new { Value = "customerRanking", Text = "Customer Performance Ranking" },
                new { Value = "staffRanking", Text = "Staff Performance Ranking" },
                new { Value = "storeRanking", Text = "Store Performance Ranking" }
            }, "Value", "Text", reportType);

            model.ArchiveFiles = new DirectoryInfo(Server.MapPath("~/App_Data/Reports/"))
            .GetFiles()
            .OrderByDescending(f => f.CreationTime)
            .ToList();

            return View(model);
        }
        

        // Generate Current Sales Report
        private async Task<object> GenerateSalesReport()
        {
            var salesData = await (from oi in db.order_items
                                   join o in db.orders on oi.order_id equals o.order_id
                                   join p in db.products on oi.product_id equals p.product_id
                                   join c in db.customers on o.customer_id equals c.customer_id
                                   join s in db.staffs on o.staff_id equals s.staff_id
                                   join b in db.brands on p.brand_id equals b.brand_id
                                   join cat in db.categories on p.category_id equals cat.category_id
                                   select new
                                   {
                                       OrderId = o.order_id,
                                       OrderDate = o.order_date,
                                       CustomerName = c.first_name + " " + c.last_name,
                                       StaffName = s.first_name + " " + s.last_name,
                                       ProductName = p.product_name,
                                       Brand = b.brand_name,
                                       Category = cat.category_name,
                                       Quantity = oi.quantity,
                                       ListPrice = oi.list_price,
                                       Discount = oi.discount,
                                       Total = oi.quantity * oi.list_price * (1 - oi.discount)
                                   }).ToListAsync();
            var dynamicList = new List<System.Dynamic.ExpandoObject>();
            foreach (var item in salesData)
            {
                IDictionary<string, object> expando = new System.Dynamic.ExpandoObject();
                foreach (var prop in item.GetType().GetProperties())
                {
                    expando.Add(prop.Name, prop.GetValue(item));
                }
                dynamicList.Add((System.Dynamic.ExpandoObject)expando);
            }

            return dynamicList;


        }

        // Generate Popular Products Report
        private async Task<object> GeneratePopularProductsReport()
        {
            var popularProducts = await (from oi in db.order_items
                                         join p in db.products on oi.product_id equals p.product_id
                                         join b in db.brands on p.brand_id equals b.brand_id
                                         join cat in db.categories on p.category_id equals cat.category_id
                                         group oi by new { p.product_id, p.product_name, b.brand_name, cat.category_name } into g
                                         orderby g.Sum(x => x.quantity) descending
                                         select new
                                         {
                                             ProductName = g.Key.product_name,
                                             Brand = g.Key.brand_name,
                                             Category = g.Key.category_name,
                                             TotalSold = g.Sum(x => x.quantity),
                                             TotalOrders = g.Count(),
                                             TotalRevenue = g.Sum(x => x.quantity * x.list_price * (1 - x.discount))
                                         }).ToListAsync();

            var dynamicList = new List<System.Dynamic.ExpandoObject>();
            foreach (var item in popularProducts)
            {
                IDictionary<string, object> expando = new System.Dynamic.ExpandoObject();
                foreach (var prop in item.GetType().GetProperties())
                {
                    expando.Add(prop.Name, prop.GetValue(item));
                }
                dynamicList.Add((System.Dynamic.ExpandoObject)expando);
            }

            return dynamicList;

        }

        // Generate Customer Performance Ranking
        private async Task<object> GenerateCustomerRankingReport()
        {
            var data = await (from o in db.orders
                              join c in db.customers on o.customer_id equals c.customer_id
                              join oi in db.order_items on o.order_id equals oi.order_id
                              group new { o, oi } by new { c.customer_id, c.first_name, c.last_name } into g
                              orderby g.Sum(x => x.oi.quantity) descending
                              select new
                              {
                                  Customer = g.Key.first_name + " " + g.Key.last_name,
                                  TotalOrders = g.Select(x => x.o.order_id).Distinct().Count(),
                                  TotalProducts = g.Sum(x => x.oi.quantity),
                                  TotalSpent = g.Sum(x => x.oi.quantity * x.oi.list_price * (1 - x.oi.discount))
                              }).ToListAsync();

            var dynamicList = new List<System.Dynamic.ExpandoObject>();
            foreach (var item in data)
            {
                IDictionary<string, object> expando = new System.Dynamic.ExpandoObject();
                foreach (var prop in item.GetType().GetProperties())
                {
                    expando.Add(prop.Name, prop.GetValue(item));
                }
                dynamicList.Add((System.Dynamic.ExpandoObject)expando);
            }

            return dynamicList;
            //return data.Select((x, i) => new { Rank = i + 1, x.Customer, x.TotalOrders, x.TotalProducts, x.TotalSpent }).ToList();
        }

        // Generate Staff Performance Ranking
        private async Task<object> GenerateStaffRankingReport()
        {
            var data = await (from o in db.orders
                              join s in db.staffs on o.staff_id equals s.staff_id
                              join oi in db.order_items on o.order_id equals oi.order_id
                              group new { o, oi } by new { s.staff_id, s.first_name, s.last_name } into g
                              orderby g.Sum(x => x.oi.quantity) descending
                              select new
                              {
                                  Staff = g.Key.first_name + " " + g.Key.last_name,
                                  TotalOrders = g.Select(x => x.o.order_id).Distinct().Count(),
                                  TotalProductsSold = g.Sum(x => x.oi.quantity),
                                  TotalRevenue = g.Sum(x => x.oi.quantity * x.oi.list_price * (1 - x.oi.discount))
                              }).ToListAsync();

            var dynamicList = new List<System.Dynamic.ExpandoObject>();
            foreach (var item in data)
            {
                IDictionary<string, object> expando = new System.Dynamic.ExpandoObject();
                foreach (var prop in item.GetType().GetProperties())
                {
                    expando.Add(prop.Name, prop.GetValue(item));
                }
                dynamicList.Add((System.Dynamic.ExpandoObject)expando);
            }

            return dynamicList;

            //return data.Select((x, i) => new { Rank = i + 1, x.Staff, x.TotalOrders, x.TotalProductsSold, x.TotalRevenue }).ToList();
        }

        // Generate Store Performance Ranking
        private async Task<object> GenerateStoreRankingReport()
        {
            var data = await (from o in db.orders
                              join st in db.stores on o.store_id equals st.store_id
                              join oi in db.order_items on o.order_id equals oi.order_id
                              group new { o, oi } by new { st.store_id, st.store_name } into g
                              orderby g.Sum(x => x.oi.quantity) descending
                              select new
                              {
                                  Store = g.Key.store_name,
                                  TotalOrders = g.Select(x => x.o.order_id).Distinct().Count(),
                                  TotalProductsSold = g.Sum(x => x.oi.quantity),
                                  TotalRevenue = g.Sum(x => x.oi.quantity * x.oi.list_price * (1 - x.oi.discount))
                              }).ToListAsync();

            var dynamicList = new List<System.Dynamic.ExpandoObject>();
            foreach (var item in data)
            {
                IDictionary<string, object> expando = new System.Dynamic.ExpandoObject();
                foreach (var prop in item.GetType().GetProperties())
                {
                    expando.Add(prop.Name, prop.GetValue(item));
                }
                dynamicList.Add((System.Dynamic.ExpandoObject)expando);
            }

            return dynamicList;

            //return data.Select((x, i) => new { Rank = i + 1, x.Store, x.TotalOrders, x.TotalProductsSold, x.TotalRevenue }).ToList();
        }

        // Chart Data Methods
        private async Task<object> GetSalesChartData()
        {
            var query = await (from oi in db.order_items
                              join o in db.orders on oi.order_id equals o.order_id
                              where o.order_date != null
                              group oi by new { o.order_date.Year, o.order_date.Month } into g
                              orderby g.Key.Year, g.Key.Month
                              select new
                              {
                                  g.Key.Year,
                                  g.Key.Month,
                                  Value = g.Sum(x => x.quantity * x.list_price * (1 - x.discount))
                              }).ToListAsync();

            
            var data = query.Select(x => new
            {
                Label = $"{x.Year}-{x.Month:D2}",
                x.Value
            }).ToList();

            return data;
        }

        private async Task<object> GetPopularProductsChartData()
        {
            return await (from oi in db.order_items
                          join p in db.products on oi.product_id equals p.product_id
                          group oi by p.product_name into g
                          orderby g.Sum(x => x.quantity) descending
                          select new { Label = g.Key, Value = g.Sum(x => x.quantity) }).Take(10).ToListAsync();
        }

        private async Task<object> GetCustomerRankingChartData()
        {
            return await (from o in db.orders
                          join c in db.customers on o.customer_id equals c.customer_id
                          join oi in db.order_items on o.order_id equals oi.order_id
                          group new { c, oi } by c.first_name + " " + c.last_name into g
                          orderby g.Sum(x => x.oi.quantity) descending
                          select new { Label = g.Key, Value = g.Sum(x => x.oi.quantity) }).Take(10).ToListAsync();
        }
        private async Task<object> GetStaffRankingChartData()
        {
            return await (from o in db.orders
                          join s in db.staffs on o.staff_id equals s.staff_id
                          join oi in db.order_items on o.order_id equals oi.order_id
                          group new { s, oi } by s.first_name + " " + s.last_name into g
                          select new { Label = g.Key, Value = g.Sum(x => x.oi.quantity) }).ToListAsync();
        }

        private async Task<object> GetStoreRankingChartData()
        {
            return await (from o in db.orders
                          join st in db.stores on o.store_id equals st.store_id
                          join oi in db.order_items on o.order_id equals oi.order_id
                          group new { st, oi } by st.store_name into g
                          select new { Label = g.Key, Value = g.Sum(x => x.oi.quantity) }).ToListAsync();
        }

        // Save Report
        [HttpPost]
        public ActionResult SaveReport(string filename, string fileType, string reportData)
        {
            try
            {
                string filePath = Path.Combine(ArchivePath, $"{filename}.{fileType}");

                if (fileType == "pdf") SaveAsPdf(filePath, reportData);
                else if (fileType == "xlsx") SaveAsExcel(filePath, reportData);

                return RedirectToAction("Reports");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction("Reports");
            }
        }

        private void SaveAsPdf(string filePath, string data)
        {
            using (Document document = new Document(PageSize.A4.Rotate()))
            {
                PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();
                document.Add(new Paragraph("BikeStores Report", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18)));
                document.Add(new Paragraph($"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n\n"));
                document.Add(new Paragraph(data));
                document.Close();
            }
        }

        private void SaveAsExcel(string filePath, string data)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Report");
                worksheet.Cell(1, 1).Value = "BikeStores Report";
                worksheet.Cell(2, 1).Value = $"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                worksheet.Cell(4, 1).Value = data;
                workbook.SaveAs(filePath);
            }
        }

        // Get Archive Files
        private List<FileInfo> GetArchiveFiles()
        {
            DirectoryInfo di = new DirectoryInfo(ArchivePath);
            return di.GetFiles().OrderByDescending(f => f.CreationTime).ToList();
        }

        public ActionResult DownloadFile(string fileName)
        {
            string filePath = Path.Combine(ArchivePath, fileName);
            if (System.IO.File.Exists(filePath))
            {
                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
                return File(fileBytes, "application/octet-stream", fileName);
            }
            return HttpNotFound();
        }

        // Delete File
        [HttpPost]
        public ActionResult DeleteFile(string fileName)
        {
            try
            {
                string filePath = Path.Combine(ArchivePath, fileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                    TempData["SuccessMessage"] = "File deleted successfully!";
                }
                else
                    TempData["ErrorMessage"] = "File not found!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Reports");
        }
        public class ReportViewModel
        {
            public string ReportType { get; set; }
            public object ReportData { get; set; }
            public object ChartData { get; set; }
            public List<FileInfo> ArchiveFiles { get; set; }
        }
    }
}