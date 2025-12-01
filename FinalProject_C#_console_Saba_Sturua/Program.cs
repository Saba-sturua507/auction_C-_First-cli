using FinalProject_C__console_Saba_Sturua.Models;

using FinalProject_C__console_Saba_Sturua.Services;
using FinalProject_C__console_Saba_Sturua.Services.AllBookService;
using FinalProject_C__console_Saba_Sturua.Models.Cards;
using FinalProject_C__console_Saba_Sturua.Models.LonasInTheBnk;
using System.ComponentModel.Design;
using FinalProject_C__console_Saba_Sturua.RunManager;


AuthManager authmanager = new AuthManager();
BookManagmentService bookmanager = new BookManagmentService(authmanager);
LibraryService libraryService = new LibraryService(authmanager);
AuctionServices auctionServices = new AuctionServices(authmanager);
ProfileManager profileManager = new ProfileManager(authmanager);
BankManager bankManager = new BankManager(authmanager);
MenuManager menu = new MenuManager(
    authmanager,
    profileManager,
    bankManager,
    bookmanager,
    libraryService,
    auctionServices);



menu.Run();




