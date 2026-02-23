using System;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using MySql.Data.MySqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CRMicroservices.Datasets;
using System.Threading.Tasks;
using System.Configuration;
using System.Linq;
using System.Drawing;

namespace CRMicroservices.Controllers
{
    [RoutePrefix("api/Reports")]
    public class ReportsController : ApiController
    {
        private string connStr = "server=192.168.1.27;user=VM5;database=bseuk;password=MARKS@123a;";

        [HttpGet]
        [Route("GetTR1Report")]
        public HttpResponseMessage GetTR1Report(int semester, int session, int starting_awardsheet_number, string month, string year, string Date)
        {
            try
            {
                ReportDocument rpt = new ReportDocument();

                if (semester == 1)
                {
                    TR1 ds = new TR1();

                    using (MySqlConnection conn = new MySqlConnection(connStr))
                    {
                        conn.Open();
                        using (MySqlCommand cmd = new MySqlCommand("GenerateDynamicQueryWithMaxMarks_Optimized2", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@semester", semester);
                            cmd.Parameters.AddWithValue("@session", session);
                            cmd.Parameters.AddWithValue("@starting_awardsheet_number", starting_awardsheet_number);

                            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                            da.Fill(ds, "TR1reportData");
                        }
                    }

                    string reportPath = HttpContext.Current.Server.MapPath("~/Reports/CrystalReport1.rpt");

                    // Optional: Write to a file for debugging
                    //File.WriteAllText(@"C:\temp\crystal_debug_log.txt", $"Attempting to load report from: {reportPath}");

                    rpt.Load(reportPath);
                    rpt.SetDataSource(ds);
                    rpt.SetParameterValue("Date", Date);
                }
                else if (semester == 2)
                {
                    TR2 ds = new TR2();

                    using (MySqlConnection conn = new MySqlConnection(connStr))
                    {
                        conn.Open();
                        using (MySqlCommand cmd = new MySqlCommand("GenerateDynamicQueryWithMaxMarks_Optimized2", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@semester", semester);
                            cmd.Parameters.AddWithValue("@session", session);
                            cmd.Parameters.AddWithValue("@starting_awardsheet_number", starting_awardsheet_number);

                            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                            da.Fill(ds, "TR2reportdata");
                        }
                    }

                    string reportPath = HttpContext.Current.Server.MapPath("~/Reports/CrystalReport2.rpt");

                    // Optional: Write to a file for debugging
                    // File.WriteAllText(@"C:\temp\crystal_debug_log.txt", $"Attempting to load report from: {reportPath}");

                    rpt.Load(reportPath); rpt.SetDataSource(ds);
                    rpt.SetParameterValue("Date", Date);
                }
                else if (semester == 3)
                {
                    TR3 ds = new TR3();

                    using (MySqlConnection conn = new MySqlConnection(connStr))
                    {
                        conn.Open();
                        using (MySqlCommand cmd = new MySqlCommand("GenerateDynamicQueryWithMaxMarks_Optimized2", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@semester", semester);
                            cmd.Parameters.AddWithValue("@session", session);
                            cmd.Parameters.AddWithValue("@starting_awardsheet_number", starting_awardsheet_number);

                            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                            da.Fill(ds, "TR3reportdata");
                        }
                    }

                    string reportPath = HttpContext.Current.Server.MapPath("~/Reports/CrystalReport3.rpt");

                    // Optional: Write to a file for debugging
                    //File.WriteAllText(@"C:\temp\crystal_debug_log.txt", $"Attempting to load report from: {reportPath}");

                    rpt.Load(reportPath); rpt.SetDataSource(ds);
                    rpt.SetParameterValue("Date", Date);
                }
                else if (semester == 4)
                {
                    TR4 ds = new TR4();

                    using (MySqlConnection conn = new MySqlConnection(connStr))
                    {
                        conn.Open();
                        using (MySqlCommand cmd = new MySqlCommand("GenerateDynamicQueryWithMaxMarks_Optimized2", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@semester", semester);
                            cmd.Parameters.AddWithValue("@session", session);
                            cmd.Parameters.AddWithValue("@starting_awardsheet_number", starting_awardsheet_number);

                            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                            da.Fill(ds, "TR4reportdata");
                        }
                    }

                    string reportPath = HttpContext.Current.Server.MapPath("~/Reports/CrystalReport4.rpt");

                    // Optional: Write to a file for debugging
                    // File.WriteAllText(@"C:\temp\crystal_debug_log.txt", $"Attempting to load report from: {reportPath}");

                    rpt.Load(reportPath); rpt.SetDataSource(ds);
                    rpt.SetParameterValue("Date", Date);
                }
                else if (semester == 44)
                {
                    Allyeardata ds = new Allyeardata();

                    using (MySqlConnection conn = new MySqlConnection(connStr))
                    {
                        conn.Open();
                        using (MySqlCommand cmd = new MySqlCommand("CalculateMarksBySession4", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@sesID", session);
                            cmd.Parameters.AddWithValue("@awardsheetnumberstart", 0);

                            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                            da.Fill(ds, "Allyearreportdata");
                        }
                    }

                    rpt.Load(HttpContext.Current.Server.MapPath("~/Reports/CrystalReport5.rpt"));
                    rpt.SetDataSource(ds);
                    rpt.SetParameterValue("AwardsheetNo", starting_awardsheet_number + 1);
                    rpt.SetParameterValue("Date", Date);
                }
                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Invalid semester value. Only 1 or 2 are allowed.");
                }

                // ✅ Pass the term parameter to Crystal Report
                if (!string.IsNullOrEmpty(month))
                {
                    rpt.SetParameterValue("Term", month); // "Term" must match your report parameter name in Crystal Report
                }
                if (!string.IsNullOrEmpty(year))
                {
                    rpt.SetParameterValue("Year", year); // "Term" must match your report parameter name in Crystal Report
                }

                rpt.PrintOptions.PaperOrientation = PaperOrientation.Landscape;
                rpt.PrintOptions.DissociatePageSizeAndPrinterPaperSize = false;

                // Export to PDF
                Stream stream = rpt.ExportToStream(ExportFormatType.PortableDocFormat);
                stream.Seek(0, SeekOrigin.Begin);

                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StreamContent(stream)
                };
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("inline")
                {
                    FileName = $"TR{semester}Report.pdf"
                };

                return response;
            }
            catch (Exception ex)
            {
                // Build a more detailed error response
                string errorDetails = $"Message: {ex.Message}\n" +
                                      $"StackTrace: {ex.StackTrace}\n";

                if (ex.InnerException != null)
                {
                    errorDetails += $"InnerException: {ex.InnerException.Message}\n" +
                                    $"InnerStackTrace: {ex.InnerException.StackTrace}\n";
                }

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, errorDetails);
            }
        }

        [HttpGet]
        [Route("GetCertificate")]
        public HttpResponseMessage GetAllCertificates(int session, int starting_awardsheet_number, string date)
        {
            string connStr = "server=192.168.1.27;user=VM5;database=bseuk;password=MARKS@123a;";
            try
            {
                using (ReportDocument rpt = new ReportDocument())
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    // Fill DataSet
                    DataSet1 ds = new DataSet1();
                    if (!ds.Tables["CertificateData"].Columns.Contains("ResizedProfilePicture"))
                        ds.Tables["CertificateData"].Columns.Add("ResizedProfilePicture", typeof(string));
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("CalculateMarksBySession3", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@sesID", session);
                        cmd.Parameters.AddWithValue("@awardsheetnumberstart", starting_awardsheet_number);

                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(ds, "CertificateData");
                    }

                    string profilePicturesBasePath = Path.Combine(@"D:\UKDELED\BSEUK_API\BSEUK\wwwroot\", "ProfilePictures");

                    string tempFolder = Path.Combine(profilePicturesBasePath, "Temp");
                    Directory.CreateDirectory(tempFolder);

                    foreach (DataRow row in ds.Tables["CertificateData"].Rows)
                    {
                        if (row["ProfilePicture"] != DBNull.Value)
                        {
                            string relativePath = row["ProfilePicture"].ToString().Replace("/", "\\");
                            string fullPath = Path.Combine(profilePicturesBasePath, Path.GetFileName(relativePath));

                            if (File.Exists(fullPath))
                            {
                                string resizedPath = Path.Combine(tempFolder, Path.GetFileName(fullPath));
                                row["ResizedProfilePicture"] = ResizeImageToFitBox(fullPath, resizedPath, 5.00f, 5.00f, 300);
                            }
                            else
                            {
                                row["ResizedProfilePicture"] = "";
                            }
                        }
                    }
                    // Load Report
                    string reportPath = HttpContext.Current.Server.MapPath("~/Reports/CrystalReport6.rpt");
                    rpt.Load(reportPath);
                    rpt.SetDataSource(ds);
                    rpt.SetParameterValue("Date", date);

                    // ✅ Export to PDF
                    Stream stream = rpt.ExportToStream(ExportFormatType.PortableDocFormat);
                    stream.Seek(0, SeekOrigin.Begin);

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StreamContent(stream)
                    };
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("inline")
                    {
                        FileName = $"CertificateReport.pdf"
                    };

                    return response;
                }
            }
            catch (Exception ex)
            {
                string errorDetails = $"Message: {ex.Message}\n" +
                                      $"StackTrace: {ex.StackTrace}\n";

                if (ex.InnerException != null)
                {
                    errorDetails += $"InnerException: {ex.InnerException.Message}\n" +
                                    $"InnerStackTrace: {ex.InnerException.StackTrace}\n";
                }

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, errorDetails);
            }
        }
        private string ResizeImageToFitBox(string inputPath, string outputPath, float widthCm, float heightCm, int dpi = 300)
        {
            try
            {
                string dir = Path.GetDirectoryName(outputPath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                int targetWidth = (int)(widthCm / 2.54f * dpi);
                int targetHeight = (int)(heightCm / 2.54f * dpi);

                using (var fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var img = Image.FromStream(fs))
                using (var newImage = new Bitmap(targetWidth, targetHeight))
                using (var g = Graphics.FromImage(newImage))
                {
                    g.Clear(Color.White);
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                    g.DrawImage(img, 0, 0, targetWidth, targetHeight);
                    newImage.SetResolution(dpi, dpi);

                    string ext = Path.GetExtension(outputPath).ToLower();
                    System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Jpeg;
                    if (ext == ".png") format = System.Drawing.Imaging.ImageFormat.Png;
                    else if (ext == ".bmp") format = System.Drawing.Imaging.ImageFormat.Bmp;

                    if (string.Equals(inputPath, outputPath, StringComparison.OrdinalIgnoreCase))
                    {
                        outputPath = Path.Combine(dir, $"{Path.GetFileNameWithoutExtension(outputPath)}_resized{ext}");
                    }

                    newImage.Save(outputPath, format);
                }

                return outputPath;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error resizing '{Path.GetFileName(inputPath)}': {ex.Message}", ex);
            }
        }



       /* //------------------------------------------------------------------------------------------------------------------------------------
        [HttpGet]
        [Route("PackingSlip")]
        public HttpResponseMessage GetPackingSlip()
        {
            string connStr = "server=192.168.1.24;user=VM2;database=deledallotment;password=MARKS@123a;";
            try
            {
                using (ReportDocument rpt = new ReportDocument())
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    // Fill DataSet
                    PackingSlip ds = new PackingSlip();
                    *//*if (!ds.Tables["CertificateData"].Columns.Contains("ResizedProfilePicture"))
                        ds.Tables["CertificateData"].Columns.Add("ResizedProfilePicture", typeof(string));*//*
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("GetCentreDetails", conn))
                    {

                        cmd.CommandType = CommandType.StoredProcedure;
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(ds, "PackingSlipData");
                    }

                    *//* string profilePicturesBasePath = Path.Combine(@"D:\UKDELED\BSEUK_API\BSEUK\wwwroot\ProfilePictures", "ProfilePictures");

                     string tempFolder = Path.Combine(profilePicturesBasePath, "Temp");
                     Directory.CreateDirectory(tempFolder);

                     foreach (DataRow row in ds.Tables["CertificateData"].Rows)
                     {
                         if (row["ProfilePicture"] != DBNull.Value)
                         {
                             string relativePath = row["ProfilePicture"].ToString().Replace("/", "\\");
                             string fullPath = Path.Combine(profilePicturesBasePath, Path.GetFileName(relativePath));

                             if (File.Exists(fullPath))
                             {
                                 string resizedPath = Path.Combine(tempFolder, Path.GetFileName(fullPath));
                                 row["ResizedProfilePicture"] = ResizeImageToFitBox(fullPath, resizedPath, 5.00f, 5.00f, 300);
                             }
                             else
                             {
                                 row["ResizedProfilePicture"] = "";
                             }
                         }
                     }*//*
                    // Load Report
                    string reportPath = HttpContext.Current.Server.MapPath("~/Reports/PackingSlip.rpt");
                    rpt.Load(reportPath);
                    rpt.SetDataSource(ds);

                    // ✅ Export to PDF
                    Stream stream = rpt.ExportToStream(ExportFormatType.PortableDocFormat);
                    stream.Seek(0, SeekOrigin.Begin);

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StreamContent(stream)
                    };
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("inline")
                    {
                        FileName = $"PackingSlip.pdf"
                    };

                    return response;
                }
            }
            catch (Exception ex)
            {
                string errorDetails = $"Message: {ex.Message}\n" +
                                      $"StackTrace: {ex.StackTrace}\n";

                if (ex.InnerException != null)
                {
                    errorDetails += $"InnerException: {ex.InnerException.Message}\n" +
                                    $"InnerStackTrace: {ex.InnerException.StackTrace}\n";
                }

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, errorDetails);
            }
        }



        [HttpGet]
        [Route("RollList")]
        public HttpResponseMessage GetRollList()
        {
            string connStr = "server=192.168.1.24;user=VM2;database=deledallotment;password=MARKS@123a;";
            try
            {
                using (ReportDocument rpt = new ReportDocument())
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    // Fill DataSet
                    RollList ds = new RollList();
                    *//*if (!ds.Tables["CertificateData"].Columns.Contains("ResizedProfilePicture"))
                        ds.Tables["CertificateData"].Columns.Add("ResizedProfilePicture", typeof(string));*//*
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("GenerateRollList", conn))
                    {

                        cmd.CommandType = CommandType.StoredProcedure;
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(ds, "RollListData");
                    }

                    *//* string profilePicturesBasePath = Path.Combine(@"D:\UKDELED\BSEUK_API\BSEUK\wwwroot\ProfilePictures", "ProfilePictures");

                     string tempFolder = Path.Combine(profilePicturesBasePath, "Temp");
                     Directory.CreateDirectory(tempFolder);

                     foreach (DataRow row in ds.Tables["CertificateData"].Rows)
                     {
                         if (row["ProfilePicture"] != DBNull.Value)
                         {
                             string relativePath = row["ProfilePicture"].ToString().Replace("/", "\\");
                             string fullPath = Path.Combine(profilePicturesBasePath, Path.GetFileName(relativePath));

                             if (File.Exists(fullPath))
                             {
                                 string resizedPath = Path.Combine(tempFolder, Path.GetFileName(fullPath));
                                 row["ResizedProfilePicture"] = ResizeImageToFitBox(fullPath, resizedPath, 5.00f, 5.00f, 300);
                             }
                             else
                             {
                                 row["ResizedProfilePicture"] = "";
                             }
                         }
                     }*//*
                    // Load Report
                    string reportPath = HttpContext.Current.Server.MapPath("~/Reports/RollList.rpt");
                    rpt.Load(reportPath);
                    rpt.SetDataSource(ds);

                    // ✅ Export to PDF
                    Stream stream = rpt.ExportToStream(ExportFormatType.PortableDocFormat);
                    stream.Seek(0, SeekOrigin.Begin);

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StreamContent(stream)
                    };
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("inline")
                    {
                        FileName = $"RollList.pdf"
                    };

                    return response;
                }
            }
            catch (Exception ex)
            {
                string errorDetails = $"Message: {ex.Message}\n" +
                                      $"StackTrace: {ex.StackTrace}\n";

                if (ex.InnerException != null)
                {
                    errorDetails += $"InnerException: {ex.InnerException.Message}\n" +
                                    $"InnerStackTrace: {ex.InnerException.StackTrace}\n";
                }

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, errorDetails);
            }
        }


        [HttpGet]
        [Route("DeskSlip")]
        public HttpResponseMessage GetDeskSlip(int centercode)
        {
            string connStr = "server=192.168.1.24;user=VM2;database=deledallotment;password=MARKS@123a;";
            try
            {
                using (ReportDocument rpt = new ReportDocument())
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    // Fill DataSet
                    DeskSlip ds = new DeskSlip();
                    *//*if (!ds.Tables["CertificateData"].Columns.Contains("ResizedProfilePicture"))
                        ds.Tables["CertificateData"].Columns.Add("ResizedProfilePicture", typeof(string));*//*
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("DESKSLIP", conn))
                    {

                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@centercode", centercode);
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(ds, "DeskSlipData");
                    }

                    string baseFolder = @"D:\UKDELED";
                    string tempFolder = Path.Combine(baseFolder, "Temp");
                    Directory.CreateDirectory(tempFolder);

                    foreach (DataRow row in ds.Tables["DeskSlipData"].Rows)
                    {
                        if (row["IMAGE_PATH"] != DBNull.Value)
                        {
                            string relativePath = row["IMAGE_PATH"].ToString().Replace("/", "\\");
                            string fullPath = Path.Combine(baseFolder, relativePath);
                            string fullpath1 = $@"{fullPath}.jpg";

                            if (File.Exists(fullpath1))
                            {
                                string resizedPath = Path.Combine(tempFolder, Path.GetFileName(relativePath));
                                string resizedImage = ResizeImageToFitBox(fullpath1, resizedPath, 5.0f, 5.0f, 300);

                                if (!string.IsNullOrEmpty(resizedImage) && File.Exists(resizedImage))
                                {
                                    row["ResizedProfilePicture"] = resizedImage;
                                }
                                else
                                {
                                    row["ResizedProfilePicture"] = "";
                                    // Log or debug here: resized image not created
                                }
                            }
                            else
                            {
                                string fullpath2 = $@"{fullPath}.jpeg";
                                if (File.Exists(fullpath2))
                                {
                                    string resizedPath = Path.Combine(tempFolder, Path.GetFileName(relativePath));
                                    string resizedImage = ResizeImageToFitBox(fullpath2, resizedPath, 5.0f, 5.0f, 300);

                                    if (!string.IsNullOrEmpty(resizedImage) && File.Exists(resizedImage))
                                    {
                                        row["ResizedProfilePicture"] = resizedImage;
                                    }
                                    else
                                    {
                                        row["ResizedProfilePicture"] = "";
                                        // Log or debug here: resized image not created
                                    }
                                }


                            }
                        }
                    }



                    // Load Report
                    string reportPath = HttpContext.Current.Server.MapPath("~/Reports/DeskSlip.rpt");
                    rpt.Load(reportPath);
                    rpt.SetDataSource(ds);
                    rpt.PrintOptions.PrinterName = "";

                    // ✅ Export to PDF
                    Stream stream = rpt.ExportToStream(ExportFormatType.PortableDocFormat);
                    stream.Seek(0, SeekOrigin.Begin);

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StreamContent(stream)
                    };
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("inline")
                    {
                        FileName = $"RollList.pdf"
                    };

                    return response;
                }
            }
            catch (Exception ex)
            {
                string errorDetails = $"Message: {ex.Message}\n" +
                                      $"StackTrace: {ex.StackTrace}\n";

                if (ex.InnerException != null)
                {
                    errorDetails += $"InnerException: {ex.InnerException.Message}\n" +
                                    $"InnerStackTrace: {ex.InnerException.StackTrace}\n";
                }

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, errorDetails);
            }
        }


        [HttpGet]
        [Route("Attendance")]
        public HttpResponseMessage GetAttendance()
        {
            string connStr = "server=192.168.1.24;user=VM2;database=deledallotment;password=MARKS@123a;";
            try
            {
                using (ReportDocument rpt = new ReportDocument())
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    // Fill DataSet
                    Attendance ds = new Attendance();
                    *//*if (!ds.Tables["CertificateData"].Columns.Contains("ResizedProfilePicture"))
                        ds.Tables["CertificateData"].Columns.Add("ResizedProfilePicture", typeof(string));*//*
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("ATTENDANCE", conn))
                    {

                        cmd.CommandType = CommandType.StoredProcedure;
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(ds, "Attendance");
                    }

                    string baseFolder = @"D:\UKDELED";
                    string tempFolder = Path.Combine(baseFolder, "Temp");
                    Directory.CreateDirectory(tempFolder);

                    foreach (DataRow row in ds.Tables["Attendance"].Rows)
                    {
                        if (row["Image"] != DBNull.Value)
                        {
                            string relativePath = row["Image"].ToString().Replace("/", "\\");
                            string fullPath = Path.Combine(baseFolder, relativePath);
                            string fullpath1 = $@"{fullPath}.jpg";

                            if (File.Exists(fullpath1))
                            {
                                string resizedPath = Path.Combine(tempFolder, Path.GetFileName(relativePath));
                                string resizedImage = ResizeImageToFitBox(fullpath1, resizedPath, 5.0f, 5.0f, 300);

                                if (!string.IsNullOrEmpty(resizedImage) && File.Exists(resizedImage))
                                {
                                    row["ResizedProfilePicture"] = resizedImage;
                                }
                                else
                                {
                                    row["ResizedProfilePicture"] = "";
                                    // Log or debug here: resized image not created
                                }
                            }
                            else
                            {
                                string fullpath2 = $@"{fullPath}.jpeg";
                                if (File.Exists(fullpath2))
                                {
                                    string resizedPath = Path.Combine(tempFolder, Path.GetFileName(relativePath));
                                    string resizedImage = ResizeImageToFitBox(fullpath2, resizedPath, 5.0f, 5.0f, 300);

                                    if (!string.IsNullOrEmpty(resizedImage) && File.Exists(resizedImage))
                                    {
                                        row["ResizedProfilePicture"] = resizedImage;
                                    }
                                    else
                                    {
                                        row["ResizedProfilePicture"] = "";
                                        // Log or debug here: resized image not created
                                    }
                                }


                            }
                        }
                    }

                    foreach (DataRow row in ds.Tables["Attendance"].Rows)
                    {
                        if (row["Sign"] != DBNull.Value)
                        {
                            string relativePath = row["Sign"].ToString().Replace("/", "\\");
                            string fullPath = Path.Combine(baseFolder, relativePath);
                            string fullpath1 = $@"{fullPath}.jpg";

                            if (File.Exists(fullpath1))
                            {
                                string resizedPath = Path.Combine(tempFolder, Path.GetFileName(relativePath));
                                string resizedImage = ResizeImageToFitBox(fullpath1, resizedPath, 5.0f, 5.0f, 300);

                                if (!string.IsNullOrEmpty(resizedImage) && File.Exists(resizedImage))
                                {
                                    row["ResizedSign"] = resizedImage;
                                }
                                else
                                {
                                    row["ResizedSign"] = "";
                                    // Log or debug here: resized image not created
                                }
                            }
                            else
                            {
                                string fullpath2 = $@"{fullPath}.jpeg";
                                if (File.Exists(fullpath2))
                                {
                                    string resizedPath = Path.Combine(tempFolder, Path.GetFileName(relativePath));
                                    string resizedImage = ResizeImageToFitBox(fullpath2, resizedPath, 5.0f, 5.0f, 300);

                                    if (!string.IsNullOrEmpty(resizedImage) && File.Exists(resizedImage))
                                    {
                                        row["ResizedSign"] = resizedImage;
                                    }
                                    else
                                    {
                                        row["ResizedSign"] = "";
                                        // Log or debug here: resized image not created
                                    }
                                }


                            }
                        }
                    }


                    // Load Report
                    string reportPath = HttpContext.Current.Server.MapPath("~/Reports/Attendance.rpt");
                    rpt.Load(reportPath);
                    rpt.SetDataSource(ds);
                    rpt.PrintOptions.PrinterName = "";

                    // ✅ Export to PDF
                    Stream stream = rpt.ExportToStream(ExportFormatType.PortableDocFormat);
                    stream.Seek(0, SeekOrigin.Begin);

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StreamContent(stream)
                    };
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("inline")
                    {
                        FileName = $"Attendance.pdf"
                    };

                    return response;
                }
            }
            catch (Exception ex)
            {
                string errorDetails = $"Message: {ex.Message}\n" +
                                      $"StackTrace: {ex.StackTrace}\n";

                if (ex.InnerException != null)
                {
                    errorDetails += $"InnerException: {ex.InnerException.Message}\n" +
                                    $"InnerStackTrace: {ex.InnerException.StackTrace}\n";
                }

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, errorDetails);
            }
        }*/


    }
}
