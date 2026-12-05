using NightmareContinue.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NightmareContinue.ViewModels
{
    public partial class AddBookViewModel : ViewModelBase
    {
        public void Add(Book book)
        {
            Db.NightmareContinueContext.Books.Add(book);
            Db.NightmareContinueContext.SaveChanges();
        }
    }
}
