using Microsoft.AspNetCore.Mvc;
using SmartStamp.Pages.Models;   
using System.IO;

[ApiController]
public class StampController : ControllerBase
{
    [HttpPost("/save-stamp")]
public IActionResult SaveStamp([FromBody] StampModel model)
{
    try
    {
        if (model == null || string.IsNullOrEmpty(model.Image))
        {
            return BadRequest("Image is empty");
        }

        if (!model.Image.Contains(","))
        {
            return BadRequest("Invalid base64 format");
        }

        var base64 = model.Image.Split(',')[1];
        var bytes = Convert.FromBase64String(base64);

        var fileName = $"stamp_{DateTime.Now.Ticks}.png";

        var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "stamps");

        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        var path = Path.Combine(folder, fileName);

        System.IO.File.WriteAllBytes(path, bytes);

        return Ok(new { path = "/stamps/" + fileName });
    }
    catch (Exception ex)
    {
        return BadRequest("ERROR: " + ex.Message);
    }
}
}