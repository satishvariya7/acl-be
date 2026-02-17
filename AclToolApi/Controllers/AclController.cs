using Microsoft.AspNetCore.Mvc;
using AclToolApi.Models;
using System.IO;

namespace AclToolApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AclController : ControllerBase
    {
        [HttpPost("scan")]
        public IActionResult Scan([FromBody] ScanRequest request)
        {
            var results = new List<object>();
            int skippedFolders = 0;

            // Validate folder
            if (string.IsNullOrEmpty(request.RootPath) || !Directory.Exists(request.RootPath))
            {
                return BadRequest(new { message = "Folder does not exist or path is empty." });
            }

            try
            {
                // Limit scan for demo to 10 subfolders
                var directories = Directory.GetDirectories(request.RootPath).Take(10);

                var users = new string[] { "Everyone", "Admins", "Users" };
                var rights = new string[] { "Read", "Write", "Full Control" };
                var rnd = new Random();

                foreach (var dir in directories)
                {
                    try
                    {
                        var dirInfo = new DirectoryInfo(dir);

                        results.Add(new
                        {
                            Name = dirInfo.Name,
                            FullPath = dirInfo.FullName,
                            Files = dirInfo.GetFiles().Length,
                            SubFolders = dirInfo.GetDirectories().Length,
                            User = users[rnd.Next(users.Length)],
                            Rights = rights[rnd.Next(rights.Length)],
                            SearchMode = request.SearchMode
                        });
                    }
                    catch (UnauthorizedAccessException)
                    {
                        // Skip folders that cannot be accessed
                        skippedFolders++;
                        continue;
                    }
                    catch
                    {
                        // Skip any other errors on individual folders
                        skippedFolders++;
                        continue;
                    }
                }

                // If no subfolders or all were skipped, include root folder
                if (!results.Any())
                {
                    var rootInfo = new DirectoryInfo(request.RootPath);
                    results.Add(new
                    {
                        Name = rootInfo.Name,
                        FullPath = rootInfo.FullName,
                        Files = rootInfo.GetFiles().Length,
                        SubFolders = rootInfo.GetDirectories().Length,
                        User = users[rnd.Next(users.Length)],
                        Rights = rights[rnd.Next(rights.Length)],
                        SearchMode = request.SearchMode
                    });
                }

                return Ok(new
                {
                    results,
                    skippedFolders,
                    message = skippedFolders > 0 ? $"{skippedFolders} folder(s) were skipped due to permission restrictions." : "Scan completed successfully."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error scanning folder: " + ex.Message });
            }
        }
    }
}
