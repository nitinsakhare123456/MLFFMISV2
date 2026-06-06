using DataAndModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;


namespace WebMIS.Areas.InceptionMIS.Controllers
{
    [Area("InceptionMIS")]
    [Authorize(Roles = "ADMIN")]
    public class VideoClipController : Controller
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Get(string url)
        {
            if (string.IsNullOrEmpty(url))
                return NotFound();

            try
            {
                using var httpClient = new HttpClient();
                var response = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);

                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var stream = await response.Content.ReadAsStreamAsync();
                var contentType = response.Content.Headers.ContentType?.ToString() ?? "video/mp4";

                return File(stream, contentType, enableRangeProcessing: true);
            }
            catch
            {
                return NotFound();
            }
        }


        [HttpGet]
        [AllowAnonymous]
        public JsonResult GetVedio(string id, string type, string lane)
        {
            //var videos = new List<string>
            //{
            //    "https://media.w3.org/2010/05/sintel/trailer.mp4",
            //    "https://interactive-examples.mdn.mozilla.net/media/cc0-videos/flower.mp4",
            //    "https://www.w3schools.com/html/mov_bbb.mp4"
            //};
            //return Json(videos);
            var videos = new List<string>();
            var con = new SqlConnection();
            try
            {
                con.ConnectionString = Info.DbConnection;
                var cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[n_z_rept].[sp_get_vedio_urls]";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@lane", lane);
                var adp = new SqlDataAdapter(cmd);
                var dataTable = new DataTable();
                adp.Fill(dataTable);

                if (dataTable.Rows.Count > 0)
                {
                    string urls = dataTable.Rows[0]["videourl"].ToString();
                    string imgIp = dataTable.Rows[0]["img_loc"].ToString();
                    if (urls != "")
                    {
                        if (urls.IndexOf(",") == -1)
                        {
                            videos.Add(imgIp + urls);
                        }
                        else
                        {
                            int i = 1;
                            string[] arr_url = urls.Split(',', StringSplitOptions.RemoveEmptyEntries);
                            foreach (string url in arr_url)
                            {
                                videos.Add(imgIp + url);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { }
            finally { if (con.State == ConnectionState.Open) con.Close(); }
            return Json(videos);
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Get_v2(string url)
        {
            if (string.IsNullOrEmpty(url))
                return NotFound();
            try
            {
                var httpClient = new HttpClient();
                var response = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                    return NotFound();
                var stream = await response.Content.ReadAsStreamAsync();
                var contentType =
                    response.Content.Headers.ContentType?.ToString()
                    ?? "video/mp4";
                return File(stream, contentType, enableRangeProcessing: true);
            }
            catch
            {
                return NotFound();
            }
        }


        [HttpGet]
        [AllowAnonymous]
        public JsonResult GetVedio_v2(string id, string type, string lane)
        {
            var videos = new List<string>();
            using var con = new SqlConnection(Info.DbConnection);
            using var cmd = new SqlCommand("[n_z_rept].[sp_get_vedio_urls]", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@lane", lane);
            con.Open();
            var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                string urls = reader["videourl"].ToString();
                string baseIp = reader["img_loc"].ToString(); // e.g. http://192.168.1.10/videos/

                string[] arr = urls.Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (var u in arr)
                {
                    var fullUrl = $"{baseIp.TrimEnd('/')}/{u.TrimStart('/')}";
                    var proxyUrl = Url.Action("Get_v2", "VideoClip", new { area = "InceptionMIS", url = fullUrl }, Request.Scheme);
                    videos.Add(proxyUrl);
                }
            }
            return Json(videos);
        }


        [HttpGet]
        [AllowAnonymous]
        public JsonResult GetVedio_ByInception(string id, string gantry, string type)
        {
            var videos = new List<string>();
            using var con = new SqlConnection(Info.DbConnection);
            using var cmd = new SqlCommand("[n_z_rept].[sp_get_vedio_urls_by_incp]", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@gantry", gantry);
            con.Open();
            var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                string urls = reader["videourl"].ToString();
                string baseIp = reader["img_loc"].ToString(); // e.g. http://192.168.1.10/videos/

                string[] arr = urls.Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (var u in arr)
                {
                    var fullUrl = $"{baseIp.TrimEnd('/')}/{u.TrimStart('/')}";
                    var proxyUrl = Url.Action("Get_v2", "VideoClip", new { area = "InceptionMIS", url = fullUrl }, Request.Scheme);
                    videos.Add(proxyUrl);
                }
            }
            return Json(videos);
        }
    }
}
