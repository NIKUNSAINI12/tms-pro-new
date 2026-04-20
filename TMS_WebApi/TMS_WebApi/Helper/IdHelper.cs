using static TMSWebAPI.Models.MasterUser;
using System.Security.Claims;

namespace TMSWebAPI.Helper
{
    public static class IdHelper
    {
        public static (bool isValid, long? id, string message) ValidateAndDecryptId(string encryptedId, string fieldName)
        {
            // Since we're using URL-safe Base64, check if the Id is a valid URL-safe Base64 string
            var isIdValidBase64String = EncryptionStaticHelper.IsBase64String(EncryptionStaticHelper.ConvertFromUrlSafeBase64(encryptedId));
            if (!isIdValidBase64String)
            {
                return (false, null, $"Invalid {fieldName}. Please provide a valid {fieldName}.");
            }

            // Decrypt the Id using the URL-safe Base64 decryption method
            var decryptedIdString = EncryptionStaticHelper.DecryptFromUrlSafeBase64(encryptedId);

            if (string.IsNullOrEmpty(decryptedIdString))
            {
                return (false, null, $"Invalid {fieldName}. Please provide a valid {fieldName}.");
            }

            // Try to parse the decrypted Id as a long
            if (!long.TryParse(decryptedIdString, out long id))
            {
                return (false, null, $"Invalid {fieldName}. Please provide a valid {fieldName}.");
            }

            // Return the parsed id if everything is valid
            return (true, id, string.Empty);
        }
        //public static (bool isValid, long? id, string message) ValidateAndDecryptIdInPassword(string encryptedId, string fieldName)
        //{
        //    // Check if the Id is a valid Base64 string
        //    var isIdValidBase64String = EncryptionStaticHelper.IsBase64String(encryptedId);
        //    if (!isIdValidBase64String)
        //    {
        //        return (false, null, $"Invalid {fieldName}. Please provide valid {fieldName}.");
        //    }

        //    // Decrypt the Id
        //    var decryptedIdString = EncryptionStaticHelper.Decrypt(encryptedId);

        //    if (string.IsNullOrEmpty(decryptedIdString))
        //    {
        //        return (false, null, $"Invalid {fieldName}. Please provide valid {fieldName}.");
        //    }

        //    // Try to parse the decrypted Id as a long
        //    if (!long.TryParse(decryptedIdString, out long id))
        //    {
        //        return (false, null, $"Invalid {fieldName}. Please provide valid {fieldName}.");
        //    }

        //    // Return the parsed id if everything is valid
        //    return (true, id, string.Empty);
        //}


    
    
    }
}




//namespace TMSWebAPI.Helper
//{
//    public static class IdHelper
//    {
//        public static (bool isValid, long? id, string message) ValidateAndDecryptId(string encryptedId, string fieldName)
//        {
//            // Check if the Id is a valid Base64 string
//            var isIdValidBase64String = EncryptionStaticHelper.IsBase64String(encryptedId);
//            if (!isIdValidBase64String)
//            {
//                return (false, null, $"Invalid {fieldName}. Please provide valid {fieldName}.");
//            }

//            // Decrypt the Id
//            var decryptedIdString = EncryptionStaticHelper.Decrypt(encryptedId);

//            if (string.IsNullOrEmpty(decryptedIdString))
//            {
//                return (false, null, $"Invalid {fieldName}. Please provide valid {fieldName}.");
//            }

//            // Try to parse the decrypted Id as a long
//            if (!long.TryParse(decryptedIdString, out long id))
//            {
//                return (false, null, $"Invalid {fieldName}. Please provide valid {fieldName}.");
//            }

//            // Return the parsed id if everything is valid
//            return (true, id, string.Empty);
//        }
//    }
//}
