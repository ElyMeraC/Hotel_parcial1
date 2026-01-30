namespace hotel.Models
    
{
    using Microsoft.EntityFrameworkCore;
    public class hotelDbcontext: DbContext
    {
        public hotelDbcontext(DbContextOptions db): base(db)
        {
            
        }
        public DbSet <HabitacionesModel> habitaciones{ get; set; }
        public DbSet <HuespedesModel> huespedes{ get; set; }    
    }
}
