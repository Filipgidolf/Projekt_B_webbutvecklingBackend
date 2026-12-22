using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services;
using Services.Interfaces;
using Models.DTO;

namespace WebApplicationRazorPages.Pages
{
    public class SeedModel : PageModel
    {
        readonly IAdminService _AdminService = null;
        readonly ILogger<SeedModel> _logger = null;

        public GstUsrInfoAllDto GuestInfo { get; set; } = new();
        
        public int  NumberOfFriends { get; set; } = 0;
        public int  NumberOfAddresses { get; set; } = 0;
        public int  NumberOfPets { get; set; } = 0;
        public int  NumberOfQuotes { get; set; } = 0;

        public SeedModel(IAdminService adminService, ILogger<SeedModel> logger)
        {
            _AdminService = adminService;
            _logger = logger;
        }

        [BindProperty]
        [Required(ErrorMessage = "You must enter a number to seed.")]
        public int NumberOfUsersToSeed { get; set; } = 100;

        [BindProperty]
        public bool RemoveSeeds { get; set; } = true;

        public async Task<IActionResult> OnGetAsync()
        {
            await _AdminService.GuestInfoAsync().ContinueWith(task =>
            {
                if (task.IsCompletedSuccessfully)
                {
                    GuestInfo = task.Result.Item;
                    NumberOfFriends = GuestInfo.Db.NrSeededFriends;
                    NumberOfAddresses = GuestInfo.Db.NrSeededAddresses;
                    NumberOfPets = GuestInfo.Db.NrSeededPets;
                    NumberOfQuotes = GuestInfo.Db.NrSeededQuotes;
                    
                }
                else if (task.IsFaulted)
                {
                    _logger.LogError(task.Exception, "Error occurred while retrieving guest info.");
                }
            });

            return Page();
        }

        public async Task<IActionResult> OnPostSeedAsync()
        {
            if (ModelState.IsValid)
            {
                if(RemoveSeeds)
                {
                    await _AdminService.RemoveSeedAsync(true);
                    await _AdminService.RemoveSeedAsync(false);
                }
                await _AdminService.SeedAsync(NumberOfUsersToSeed);
                return RedirectToPage("/Index");
            }
            return Page();
        }
       
    }
}