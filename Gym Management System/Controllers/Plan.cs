using Gym_Management_System.DB_Context;
using Gym_Management_System.Repos.Classes;
using Gym_Management_System.Repos.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;




namespace Gym_Management_System.Controllers
{
    public class Plan : Controller       // yt3aml  only m3 http request
    {
        // هعمل اكشن تجبلى كل البلان من الداتا بيز 
        // محتاج اروح اكلم الداتا بيز 
        //private GymDbContext dbContext = new();

        public IActionResult Test()
        {
            return View("hamada");
        }


        //public async Task<IActionResult> Index()
        //{ 
        //    var plans = await dbContext.Plans.ToListAsync();
        //    return View(plans);                             // plans in dbset 
        // الكنترولر بيطلب بيانات من الداتا بيز بيخزنها فى البلانز 
        // بيبعت البيانات للفيو  باستخدام بلانز فيو 
        // الفيو بتبسقبل البيانات وتعرضها للمستخدم 


        // كل اكشن ليه فيو و يعنى لو الكنترولر فيه 10 اكشن كل واحد بيرجع فيو مختلف


        //        View()  افتح View بنفس اسم الأكشن
        //         View(plans) افتح View بنفس اسم الأكشن وابعتلها البيانات
        //         View("hamada")  افتح View اسمها hamada
        //         View("hamada", plans)   افتح hamada وابعتلها البيانات



        // session 3 video 2
        // بعد لما عملت انتر فيس وعملت ريبو للبلان همسح السطور الى بستدعى فيها الداتا بيز فوق 
        //private GymDbContext dbContext = new();
        //   public async Task<IActionResult> Index()
        //{
        //    // var plans = await dbContext.Plans.ToListAsync();
        //   // return View(plans);
        //}





        //  session 3 video 3 dependency Injection
        private readonly IPlan _newRepo;   //  الكنرتولر هنا عاوز العمليات الى ف الانترفيس وبيقول حطها فى متغير جديد اسمه نيو ريبو

        public Plan(IPlan planRepo)
        {
            _newRepo = planRepo;  // PlanRepo هنا ده مش معناه الريبو نفسه لا ده اوبجكت منه طيب انا عرفت الاوبجكت ده فين روح عرفه فى البروجرام فايل 
        }


        public async Task<IActionResult>Index() 
        {
            var plans = await _newRepo.GetAllPlansAsync();  // _newRepo انا ش عارف عملت كدة ليه 
            return View(plans);
        }


    
        // edit
        public  async Task<IActionResult> Edit(int id)
        {
            if (id < 0) { return RedirectToAction(nameof (Index) ); }

            var plan = await _newRepo.GetAllPlansById(id);           // مهم ف الفيديو حاجة تانبة مشتغلتش معايا 

            if(plan is null) { return RedirectToAction(nameof(Index)); }
            if (!plan.IsActive) { return RedirectToAction(nameof(Index)); }

            // check if plan for inActive Membership
            //var isPlanRegistered = await MembershipRepo.AnySync(m=>m.PlanId == id && m.)


            return View();
        }

    

        



    }
}
