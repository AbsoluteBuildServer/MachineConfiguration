using Microsoft.Deployment.WindowsInstaller;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CustomActions.Common
{
    public static class SessionExtensions
    {
        public static T GetActionData<T>(this Session session, string parameterName, T defaultValue)
        {
            if (string.IsNullOrEmpty(parameterName))
            {
                throw new ArgumentNullException("parameterName");
            }

            if (!session.CustomActionData.ContainsKey(parameterName))
            {
                session.Log(string.Format("{0}=(EMPTY)", parameterName));
                return defaultValue;
            }

            var data = session.CustomActionData[parameterName];
            session.Log(string.Format("{0}={1}", parameterName, data));

            return (T)Convert.ChangeType(data, typeof(T));
        }

        public static void ExtractDatabase(this Session session, string outputFile, string format)
        {
            if (format.ToLower() == "xml")
            {
                ExtractXml(session, outputFile);
            }

            if (format.ToLower() == "html")
            {
                ExtractHtml(session, outputFile);
            }
        }

        private static void ExtractXml(Session session, string outputFile)
        {
            var document = GetXml(session);
            document.Save(outputFile);
        }

        private static XDocument GetXml(Session session)
        {
            var document = new XDocument(new XDeclaration("1.0", "utf-8", "yes"));

            try
            {
                var databaseElement = new XElement("database");
                var tablesElement = new XElement("tables");

                //
                // Do not iterate session.Database.Tables collection with foreach. 
                // It may throw an exception due to an inner bug (like invalid table names).
                //
                // The following fails as well:
                //var tableNames = session.Database.ExecuteStringQuery("SELECT 'Name' FROM '_Tables'").ToArray();
                //
                // Get only the table we actually use:
                var tableNames = new string[] { "ModuleSignature" };

                foreach (var tableName in tableNames)
                {
                    TableInfo table = null;
                    try
                    {
                        table = session.Database.Tables[tableName];
                    }
                    catch (Exception ex)
                    {
                        session.Log(string.Format("GetXml failed to get table: {0}. {1}", tableName, ex.Message));
                        continue;
                    }

                    //
                    // Some tables have no data and empty column names. Skip those.
                    //
                    var hasColumnNames = table.Columns.Any(c => !string.IsNullOrEmpty(c.Name));
                    if (!hasColumnNames)
                    {
                        continue;
                    }

                    var tableElement = new XElement("table",
                                                    new XAttribute("name", table.Name));

                    try
                    {
                        var entireData = session.Database.ExecuteStringQuery(table.SqlSelectString);

                        //
                        // entireData holds all the data in the table flat. Each part is a value of a column,
                        // there is not indicator when start data of the next row of the table.
                        // We'll have to manage that ourselves, we'll use the table.Columns.Count for that.
                        //
                        var columnCounter = 0;
                        var columnCount = table.Columns.Count;

                        XElement row = null;

                        foreach (var data in entireData)
                        {
                            columnCounter++;

                            if (columnCounter == 1)
                            {
                                //
                                // Open a new row.
                                //
                                row = new XElement("row");
                            }

                            string value = null;
                            if (string.IsNullOrEmpty(data))
                            {
                                value = "";
                            }
                            else
                            {
                                value = Escape(data);
                            }

                            row.Add(new XAttribute(table.Columns[columnCounter - 1].Name, value));

                            if (columnCounter == columnCount)
                            {
                                //
                                // Elapse the columnCounter to create a new row.
                                //
                                tableElement.Add(row);
                                columnCounter = 0;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        session.Log(string.Format("GetXml failed: {0}", ex.Message));
                    }
                    finally
                    {
                        tablesElement.Add(tableElement);
                    }
                }

                databaseElement.Add(tablesElement);
                document.Add(databaseElement);
            }
            catch (Exception ex)
            {
                session.Log("GetXml failed: " + ex.ToString());
            }

            return document;
        }

        private static void ExtractHtml(Session session, string outputFile)
        {
            try
            {
                var html = new StringBuilder();

                html.AppendLine("<html>");
                html.AppendLine("<style>");
                html.AppendLine("th { background-color:dodgerblue; color:white; }");

                html.AppendLine("</style>");
                html.AppendLine("<body>");

                foreach (var table in session.Database.Tables)
                {
                    //
                    // Some tables have no data and empty column names. Skip those.
                    //
                    var hasColumnNames = table.Columns.Any(c => !string.IsNullOrEmpty(c.Name));
                    if (!hasColumnNames)
                    {
                        continue;
                    }

                    session.Log("ExtractDatabase table: " + table.Name + ". SQL: " + table.SqlSelectString);

                    html.AppendLine(string.Format("<h2>Table: {0}</h2>", table.Name));
                    html.AppendLine("<table cellpadding='0' cellspancing='0' border='1'>");
                    html.AppendLine("<tr>");
                    foreach (var column in table.Columns)
                    {
                        html.AppendLine(string.Format("<th>{0}</th>", column.Name));
                    }
                    html.AppendLine("</tr>");

                    try
                    {
                        var entireData = session.Database.ExecuteStringQuery(table.SqlSelectString);

                        //
                        // entireData holds all the data in the table flat. Each part is a value of a column,
                        // there is not indicator when start data of the next row of the table.
                        // We'll have to manage that ourselves, we'll use the table.Columns.Count for that.
                        //
                        var columnCounter = 0;
                        var columnCount = table.Columns.Count;

                        foreach (var data in entireData)
                        {
                            columnCounter++;

                            if (columnCounter == 1)
                            {
                                //
                                // Open a new row.
                                //
                                html.AppendLine("<tr>");
                            }

                            string value = null;
                            if (string.IsNullOrEmpty(data))
                            {
                                value = "<br/>";
                            }
                            else
                            {
                                value = Escape(data);
                            }

                            html.AppendLine(string.Format("<td>{0}</td>", value));

                            if (columnCounter == columnCount)
                            {
                                //
                                // Close the row.
                                //
                                html.AppendLine("</tr>");
                                columnCounter = 0;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        session.Log("ExtractHtml failed: " + ex.Message);
                    }
                    finally
                    {
                        html.AppendLine("</table>");
                        html.AppendLine("<br/><br/><br/>");
                    }
                }

                html.AppendLine("</body>");
                html.AppendLine("</html>");

                File.WriteAllText(outputFile, html.ToString());
            }
            catch (Exception ex)
            {
                session.Log("ExtractDatabase failed: " + ex.ToString());
            }
        }

        private static string Escape(string value)
        {
            if (value.Contains("&"))
            {
                value = value.Replace("<", "&amp;");
            }
            if (value.Contains("<"))
            {
                value = value.Replace("<", "&lt;");
            }
            if (value.Contains(">"))
            {
                value = value.Replace("<", "&gt;");
            }
            return value;
        }
    }
}
