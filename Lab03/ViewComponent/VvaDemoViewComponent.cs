using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Framework.XamlTypes;
using System.Collections.Generic;
using VvaLab03.Models;

namespace VvaLab03.ViewComponents
{
    public class VvaDemoViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            List<Category> categories = new List<Category>()
            {
                new Category {Id=1,Name="Điện tử" },
                new Category {Id=2,Name="Điện Lạnh"},

                new Category {Id=3,Name="Đồ gia dụng"},
                new Category {Id=4,Name="Tiện ích"},
            };
            return View(categories);
        }
    }
}