using System;
using CRUDAppUsingAspCoreWebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CRUDAppUsingAspCoreWebApi.Controllers;

public class StudentController : Controller
{

    private string url = "https://localhost:7043/api/StudentApi/";
    private HttpClient client = new HttpClient();



    [HttpGet]
    public IActionResult Index()
    {
        List<Student> students = new List<Student>();
        HttpResponseMessage response = client.GetAsync(url).Result;
        if (response.IsSuccessStatusCode)
        {
            string result = response.Content.ReadAsStringAsync().Result;
            var data = JsonConvert.DeserializeObject<List<Student>>(result);
            if (data != null)
            {
                students = data;
            }
        }
        return View(students);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Student std)
    {
        string data = JsonConvert.SerializeObject(std);
        StringContent content = new StringContent(data, System.Text.Encoding.UTF8, "application/json");
        HttpResponseMessage response = client.PostAsync(url, content).Result;
        if (response.IsSuccessStatusCode)
        {
            TempData["insert_message"] = "Student inserted successfully";
            return RedirectToAction("Index");
        }
        return View();
    }

    [HttpGet]
    public IActionResult Edit(int Id)
    {
        Student std = new Student();
        HttpResponseMessage response = client.GetAsync(url + Id).Result;
        if (response.IsSuccessStatusCode)
        {
            string result = response.Content.ReadAsStringAsync().Result;
            var data = JsonConvert.DeserializeObject<Student>(result);
            if (data != null)
            {
                std = data;
            }
        }
        return View(std);
    }


    [HttpPost]
    public IActionResult Edit(Student std)
    {
        string data = JsonConvert.SerializeObject(std);
        StringContent content = new StringContent(data, System.Text.Encoding.UTF8, "application/json");
        HttpResponseMessage response = client.PutAsync(url + std.Id, content).Result;
        if (response.IsSuccessStatusCode)
        {
            TempData["update_message"] = "Student updated successfully";
            return RedirectToAction("Index");
        }
        return View();
    }

    [HttpGet]
    public IActionResult Details(int Id)
    {
        Student std = new Student();
        HttpResponseMessage response = client.GetAsync(url + Id).Result;
        if (response.IsSuccessStatusCode)
        {
            string result = response.Content.ReadAsStringAsync().Result;
            var data = JsonConvert.DeserializeObject<Student>(result);
            if (data != null)
            {
                std = data;
            }
        }
        return View(std);
    }

    [HttpGet]
    public IActionResult Delete(int Id)
    {
        Student std = new Student();
        HttpResponseMessage response = client.GetAsync(url + Id).Result;
        if (response.IsSuccessStatusCode)
        {
            string result = response.Content.ReadAsStringAsync().Result;
            var data = JsonConvert.DeserializeObject<Student>(result);
            if (data != null)
            {
                std = data;
            }
        }
        return View(std);
    }
    
    [HttpPost,ActionName("Delete")]
    public IActionResult DeleteConfirmed(int Id)
    {
        
        HttpResponseMessage response = client.DeleteAsync(url + Id).Result;
        if (response.IsSuccessStatusCode)
        {

            TempData["delete_message"] = "Student deleted successfully";
            return RedirectToAction("Index");  
        }
        return View();
    }
    
       
    

}
