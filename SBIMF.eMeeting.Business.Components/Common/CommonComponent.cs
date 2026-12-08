using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.Infra.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components.Common
{
    public class CommonComponent
    {
        public string EncryptText(string input) => AesEncryption.EncryptString(input);
        public string DecryptText(string input) => AesEncryption.DecryptString(input);
        public string EncryptCOnnectionString(string input) => EncryptorHelper.EncryptString(input);
        public string DecryptConnectionString(string input) => EncryptorHelper.DecryptString(input);



        private static readonly HashSet<string> SkipEncryptionWords = new(StringComparer.OrdinalIgnoreCase)
            {
                "Approved",
                "Pending",
                "Declined"
            };


        public T EncryptOnlyStringFields<T>(T obj)
        {
            if (obj == null) return default!;

            var type = typeof(T);
            var props = type.GetProperties();

            foreach (var prop in props)
            {
                if (prop.CanRead && prop.CanWrite && prop.PropertyType == typeof(string))
                {
                    var val = (string?)prop.GetValue(obj);
                    if (string.IsNullOrEmpty(val))
                    {
                        prop.SetValue(obj, EncryptText(""));
                    }
                    else{
                        if (SkipEncryptionWords.Contains(val))
                            continue;

                        if (val.Contains(','))
                            continue;
                        prop.SetValue(obj, EncryptText(val));
                    }
                }
            }

            return obj;
        }

        public T EncryptAllFieldsExcept<T>(T obj, IEnumerable<string>? skipFields)
        {
            if (obj == null) return default!;

            var skipFieldNames = new HashSet<string>(
                skipFields ?? Enumerable.Empty<string>(),
                StringComparer.OrdinalIgnoreCase
            );

            var type = typeof(T);
            var props = type.GetProperties();

            foreach (var prop in props)
            {
                if (!prop.CanRead || !prop.CanWrite)
                    continue;

                if (skipFieldNames.Contains(prop.Name))
                    continue;

                var value = prop.GetValue(obj);
                if (value != null)
                {
                    var stringValue = value.ToString();
                    var encrypted = EncryptText(stringValue);
                    prop.SetValue(obj, encrypted);
                }
            }

            return obj;
        }


        public T DecryptOnlyStringFields<T>(T obj)
        {
            if (obj == null) return default!;

            var type = typeof(T);
            var props = type.GetProperties();

            foreach (var prop in props)
            {
                if (prop.CanRead && prop.CanWrite && prop.PropertyType == typeof(string))
                {
                    var val = (string?)prop.GetValue(obj);
                    if (!string.IsNullOrEmpty(val))
                    {
                        if (SkipEncryptionWords.Contains(val))
                            continue;

                        try
                        {
                            prop.SetValue(obj, DecryptText(val));
                        }
                        catch
                        {
                            prop.SetValue(obj, null); 
                        }
                    }
                }
            }

            return obj;
        }





        /*  public T DecryptAllFieldsExcept<T>(T obj, IEnumerable<string>? skipFields)
          {
              if (obj == null) return default!;

              var skipFieldNames = new HashSet<string>(
                  skipFields ?? Enumerable.Empty<string>(),
                  StringComparer.OrdinalIgnoreCase
              );

              var type = typeof(T);
              var props = type.GetProperties();

              foreach (var prop in props)
              {
                  if (!prop.CanRead || !prop.CanWrite)
                      continue;

                  if (skipFieldNames.Contains(prop.Name))
                      continue;

                  if (prop.PropertyType == typeof(string))
                  {
                      var val = (string?)prop.GetValue(obj);

                      if (!string.IsNullOrEmpty(val))
                      {
                          if (SkipEncryptionWords.Contains(val))
                              continue;

                          try
                          {
                              var decrypted = DecryptText(val);
                              prop.SetValue(obj, decrypted);
                          }
                          catch
                          {
                              prop.SetValue(obj, null); // You can handle/log the error if needed
                          }
                      }
                  }
              }

              return obj;
          }
  */

        public T DecryptAllFieldsExcept<T>(T obj, IEnumerable<string>? skipFields)
        {
            if (obj == null) return default!;

            // If obj is a collection (List, IEnumerable, etc.), loop through items
            if (obj is System.Collections.IEnumerable collection && !(obj is string))
            {
                foreach (var item in collection)
                {
                    if (item != null)
                    {
                        // Recurse into each DTO item
                        DecryptAllFieldsExcept<object>(item, skipFields);
                    }
                }
                return obj;
            }

            var skipFieldNames = new HashSet<string>(
                skipFields ?? Enumerable.Empty<string>(),
                StringComparer.OrdinalIgnoreCase
            );

            var type = obj.GetType();
            var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in props)
            {
                if (!prop.CanRead || !prop.CanWrite)
                    continue;

                // Skip indexers
                if (prop.GetIndexParameters().Length > 0)
                    continue;

                // Skip explicitly requested fields
                if (skipFieldNames.Contains(prop.Name))
                    continue;

                if (prop.PropertyType == typeof(string))
                {
                    var val = (string?)prop.GetValue(obj);

                    if (!string.IsNullOrEmpty(val))
                    {
                        if (SkipEncryptionWords.Contains(val))
                            continue;

                        try
                        {
                            var decrypted = DecryptText(val);
                            prop.SetValue(obj, decrypted);
                        }
                        catch
                        {
                            prop.SetValue(obj, null); // If decryption fails
                        }
                    }
                }
            }

            return obj;
        }



        // Encrypts all string fields in a list of DTOs
        /* public List<T> EncryptOnlyStringFields<T>(List<T> list)
         {
             if (list == null) return new List<T>();

             foreach (var item in list)
             {
                 EncryptOnlyStringFields(item);
             }

             return list;
         }
 */


        // Decrypts all string fields in a list of DTOs
        public List<T> DecryptOnlyStringFields<T>(List<T> list)
        {
            if (list == null) return new List<T>();

            foreach (var item in list)
            {
                DecryptOnlyStringFields(item);
            }

            return list;
        }
        public List<ATRUserEmailDto> DecryptATRUserEmails(List<ATRUserEmailDto> list)
        {
            if (list == null) return new List<ATRUserEmailDto>();

            foreach (var item in list)
            {
                // Decrypt ReportingAuthorityEmail if not null/empty
                if (!string.IsNullOrEmpty(item.ReportingAuthorityEmail))
                {
                    try
                    {
                        item.ReportingAuthorityEmail = DecryptText(item.ReportingAuthorityEmail);
                    }
                    catch
                    {
                        item.ReportingAuthorityEmail = null;
                    }
                }

                // Decrypt UserListEmails individually
                if (!string.IsNullOrEmpty(item.UserListEmails))
                {
                    try
                    {
                        var emails = item.UserListEmails
                                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                        .Select(e => DecryptText(e.Trim()));
                        item.UserListEmails = string.Join(", ", emails);
                    }
                    catch
                    {
                        item.UserListEmails = null;
                    }
                }
            }

            return list;
        }




    }
}
