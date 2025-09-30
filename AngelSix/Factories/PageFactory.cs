using System;
using AngelSix.Data;
using AngelSix.ViewModels;

namespace AngelSix.Factories;

public class PageFactory(Func<ApplicationPageNames, PageViewModel> factory)
{
    public PageViewModel GetPageViewModel(ApplicationPageNames pageName) => factory.Invoke(pageName);
}