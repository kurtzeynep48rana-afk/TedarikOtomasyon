using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;

namespace TedarikOtomasyonu
{
    public static class FirebaseBaglanti
    {
        public static IFirebaseConfig config = new FirebaseConfig
        {
            AuthSecret = "x2fwGPvhIgr9t1GlURt1BG2msRcRrjPpJTC2zAtY",
            BasePath = "https://tedarik-3ee35-default-rtdb.firebaseio.com/"
        };

        public static IFirebaseClient client;
    }
}