using System;

namespace FinalProject__
{
    public static class Model
    {
        public static string name { get; set; }
        public static string user_level { get; set; }
        public static string user_id { get; set; }

        // Method untuk clear data saat logout
        public static void Clear()
        {
            name = "";
            user_level = "";
            user_id = "";
        }
    }
}