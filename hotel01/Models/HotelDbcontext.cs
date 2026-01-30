namespace Hotel.Models
    
{
    using Microsoft.EntityFrameworkCore;
    public class HotelDbcontext: DbContext
    {
        public HotelDbcontext(DbContextOptions db): base(db)
        {
            
        }
        public DbSet <HabitacionesModel> Habitaciones{ get; set; }
        public DbSet <HuespedesModel> Huespedes{ get; set; }    
    }
}
