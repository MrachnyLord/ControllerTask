namespace ControllerTask
{
    //    Завдання 1

    //Створіть веб-додаток з інтерфейсом користувача, що представляє простий калькулятор.
    //Програма повинна мати два поля введення для числових значень та кілька кнопок для арифметичних дій.
    //Реалізуйте контролер, який оброблятиме запити та виконуватиме арифметичні дії.

    //Завдання 2

    //Створіть контролер, який відображає користувачеві інформацію про його IP адресу та браузер, яким той виконав запит.

    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Calculator}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
