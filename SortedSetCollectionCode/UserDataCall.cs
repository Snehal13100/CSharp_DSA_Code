using SortedSetCollectionCode.Entity;
using SortedSetCollectionCode.Helper.UserHelper;
using System;
using System.Collections.Generic;

namespace SortedSetCollectionCode
{
    public class UserDataCall
    {
        public static void Run()
        {
            UsernameWiseSort uws = new UsernameWiseSort();
            SortedSet<User> user = new SortedSet<User>(uws);

            User u1 = new User(234, "Snehal", "tirpudesneh38@gmail.com");
            User u2 = new User(235, "Amruta", "amruta45@gmail.com");

            // Add data
            user.Add(u1);
            user.Add(u2);

            // Print data
            foreach (var u in user)
            {
                Console.WriteLine(u);
            }
        }
    }
}