// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("cSbWMNeKVF0fp9ZvEizioTjNrTo0ONEj38oXQfriYUYYJ1TQgBdM/f3bsCbEFpiqk2UHAQd9+W5D3KgPfM5NbnxBSkVmygTKu0FNTU1JTE9hZuzdHRZGJiuQAaPOPYpxeH1m7lRB8JshgCtcDAUvvhKYhiS/FUwG4jwvBjv5lr02cugIRxIAaLdvWn6DaSaHiBXU43UwMoGdfuDEwTFj3IRTLKpcTzOGKxM4wxWoDqemPDtKzk1DTHzOTUZOzk1NTKHlpwb27Mnv6d+XY9rsfhTPGh9c5Ipu29NSo7f9NZMb9LeTk1EfRnqDbOlOCklewbVxxXZ7lpeTjDB7QfU0PYjFq5PKfuSuPKx2itpFqzS/gygE6qx6ukZvhVRLUuFpVU5PTUxN");
        private static int[] order = new int[] { 5,13,4,5,10,5,8,11,10,13,13,11,13,13,14 };
        private static int key = 76;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
