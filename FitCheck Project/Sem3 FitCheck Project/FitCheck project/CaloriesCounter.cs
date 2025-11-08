using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Linq;
using System.Net;
using System.IO;
using System.Collections;

namespace FitCheck_project
{
    class CaloriesCounter
    {
        public static double Calories(float weight, float height, int age, int sex, int exercise)
        {
            if (sex == 1)//female
            {
                double bmr = 10 * weight + 6.25 * height - 5 * age - 161;
                if (exercise == 1)
                { return bmr * 1.375; }
                else { return bmr * 1.2; }
            }
            else//male
            {
                double bmr = 10 * weight + 6.25 * height - 5 * age + 5;
                if (exercise == 1)
                {
                    double cal = bmr * 1.375;

                    return cal;
                }
                else
                {
                    double cal = bmr * 1.2;
                    return cal;
                }
            }
        }
        public static string GetResult(string query, string url)

        {

            // Create a request for the URL. 		
            WebRequest request = WebRequest.Create(url + query);
            // If required by the server, set the credentials.
            request.Credentials = CredentialCache.DefaultCredentials;
            request.ContentType = "application/json";
            request.Headers["X-API-KEY"] = "6c8xQ1dGhGhdDZC5lmns4g==KUGBvBR7MGkileC6";
            // Get the response.
            try
            {
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                // Display the status.
                Console.WriteLine(response.StatusDescription);
                // Get the stream containing content returned by the server.
                Stream dataStream = response.GetResponseStream();
                // Open the stream using a StreamReader for easy access.
                StreamReader reader = new StreamReader(dataStream, Encoding.UTF8);
                // Read the content.
                string responseFromServer = reader.ReadToEnd();
                reader.Close();
                dataStream.Close();
                response.Close();

                return responseFromServer.Substring(1, responseFromServer.Length - 2);
            }

            //catch (Exception e)
            //{
            //    return e.Message;
            //}
            catch (WebException e)
            {
                Console.WriteLine("This program is expected to throw WebException on successful run." +
                                    "\n\nException Message :" + e.Message);
                if (e.Status == WebExceptionStatus.ProtocolError)
                {
                    Console.WriteLine("Status Code : {0}", ((HttpWebResponse)e.Response).StatusCode);
                    return ((HttpWebResponse)e.Response).StatusDescription;
                }
                return null;
            }

        }

        public static float GETCALORIES(string food, string url)
        {
            var json = JObject.Parse(GetResult(food,url));
            var cal = json["calories"];
            return (float)cal;
        }
        public static float GETCaloriesPerServingsize(string food, float ginput, string url, out string h)
        {
            try
            {
                var json = JObject.Parse(GetResult(food, url));
                var serving = json["serving_size_g"];
                float calpersize = (ginput * GETCALORIES(food, url)) / (float)serving;
                h = null;
                return calpersize;
            }
            catch (Exception)
            {
                Console.WriteLine("Check your internet");
                h="Can't find what you're looking for? Check your internet connection or make sure you entered a valid input";
                return 0;
            }

        }
        public static recipe GetRecipe(string query, string url, out string k)

        {
            try
            {
                string resp = GetResult(query, url);

                //Debug.WriteLine(resp);
                recipe REC = new recipe();
                JObject jrecipe = JObject.Parse(resp);
                //Debug.WriteLine(jrecipe);
                REC = (recipe)jrecipe.ToObject(REC.GetType());
                k = null;

                return REC;
            }
            catch
            {
                k = "An error occured, try after checking your Internet connection";
                return null;
                
            }

        }
        public static quotes GetQuote(string query, string url, out string m)
        {try
            {
                string resp = GetResult(query, url);
                quotes q = new quotes();
                JObject jquote = JObject.Parse(resp);
                //Debug.WriteLine(jquote);
                q = (quotes)jquote.ToObject(q.GetType());
                // msg = "succesful";
                //h = "";
                m = null;
                return q;
            }
            catch (Exception)
            {
               m="An error occured, try after checking your Internet connection";
                
                return null;
            }

        }
        public static string Undo(string s)
        {
            Stack st = new Stack();

            if (s.Length > 0)//not empty
            {
                int lastindex = s.Length - 1;
                string a = s.Substring(lastindex);//ekher element
                st.Push(a);
                s = s.Substring(0, lastindex);
                return s;
            }
            else
                return null;

        }



    }
    }
