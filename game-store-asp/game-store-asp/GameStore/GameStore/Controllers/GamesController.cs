using GameStore.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GameStore.Controllers
{
    public class GamesController : Controller
    {
        GameStoreEntities db = new GameStoreEntities();
        // GET: Games
        public ActionResult Index()
        {
            var listGame = from sp in db.SanPham
                           select sp;
            var query = listGame.Include("HinhAnh");
            return View(listGame.ToList());
        }

        public ActionResult DanhMuc(int? id)
        {   
            /* nếu không có mã danh mục sẽ báo lỗi*/
            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            /* tìm kiếm sản phẩm theo mã danh mục*/
            var listGame = from sp in db.SanPham
                               where sp.maDM == id
                               select sp;

            /* lấy hình ảnh ứng với sản phẩm*/
            var query = listGame.Include("DanhMuc").Include("HinhAnh");

            /* Nếu không có sản phẩm nào sẽ báo lỗi*/
            if (query!=null)
                return View(listGame.ToList());

            return HttpNotFound();

         
            
           
        }

        public ActionResult ChiTietSP(int? id)
        {
           if(id== null) 
          return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            var game = from sp in db.SanPham
                       where sp.maSP == id
                       select sp;
            var query = game.Include("DanhMuc").Include("HinhAnh");
                 
            return View(query.ToList());
        }


        public ActionResult Search(string keyword)
        {
            var listGame = from sp in db.SanPham
                           select sp;
            var query = listGame.Include("HinhAnh");

            if (!String.IsNullOrEmpty(keyword))
            {
                keyword = keyword.ToLower();
                query = query.Where(b => b.tenSP.ToLower().Contains(keyword));
            }

            return View(query.ToList());
        }
    }
}