using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace NetXmlProject
{
    static class Examples
    {
        public static void NetXmlExample()
        {
            XmlDocument doc = new XmlDocument();
            doc.Load("employees.xml");

            XmlElement? root = doc.DocumentElement;

            if (root is null) return;
            //ElementPrint();
            //EmployeesCreate();

            void ElementPrint()
            {
                foreach (XmlElement element in root)
                {
                    Console.WriteLine($"{element.Name}");

                    foreach (XmlAttribute attribute in element.Attributes)
                        Console.WriteLine($"\t{attribute.Name}: {attribute.Value}");
                    Console.WriteLine();

                    foreach (XmlNode child in element.ChildNodes)
                        Console.WriteLine($"\t{child.Name}: {child.InnerText}");
                    Console.WriteLine();
                }
            }

            void EmployeesCreate()
            {
                List<Employee> employees = new List<Employee>();

                foreach (XmlElement element in root)
                {
                    Employee employee = new Employee();
                    employee.Gender = (element.Attributes["gender"]?.Value == "male") ? Gender.Male : Gender.Female;
                    foreach (XmlNode node in element.ChildNodes)
                    {
                        switch (node.Name.ToLower())
                        {
                            case "name":
                                employee.Name = node.InnerText;
                                break;
                            case "birthdate":
                                employee.BirthDate = DateTime.Parse(node.InnerText);
                                break;
                            case "position":
                                employee.Position = node.InnerText;
                                break;
                            case "salary":
                                employee.Salary = Decimal.Parse(node.InnerText);
                                break;
                        }
                    }
                    employees.Add(employee);
                }

                employees.ForEach(e => Console.WriteLine(e));
            }

            void EmployeesAppendXml()
            {
                var employees = Employee.Employees();

                foreach (var employee in employees)
                {
                    XmlElement element = doc.CreateElement(employee.GetType().Name.ToLower());
                    // nameof(employee).ToLower()

                    XmlAttribute attribute = doc.CreateAttribute(nameof(employee.Gender).ToLower());
                    XmlText attributeValue = doc.CreateTextNode(
                        Gender.GetName(typeof(Gender), employee.Gender)?.ToLower());
                    attribute.AppendChild(attributeValue);
                    element.Attributes.Append(attribute);

                    XmlElement name = doc.CreateElement(nameof(employee.Name).ToLower());
                    XmlText nameValue = doc.CreateTextNode(employee.Name);
                    name.AppendChild(nameValue);
                    element.AppendChild(name);

                    XmlElement birthdate = doc.CreateElement(nameof(employee.BirthDate).ToLower());
                    XmlText birthdateValue = doc.CreateTextNode(employee.BirthDate.ToShortDateString());
                    birthdate.AppendChild(birthdateValue);
                    element.AppendChild(birthdate);

                    XmlElement position = doc.CreateElement(nameof(employee.Position).ToLower());
                    XmlText positionValue = doc.CreateTextNode(employee.Position);
                    position.AppendChild(positionValue);
                    element.AppendChild(position);

                    XmlElement salary = doc.CreateElement(nameof(employee.Salary).ToLower());
                    XmlText salaryValue = doc.CreateTextNode(employee.Salary.ToString());
                    salary.AppendChild(salaryValue);
                    element.AppendChild(salary);

                    root.AppendChild(element);
                }

                doc.Save("employees.xml");
            }
        }

        public static void XmlSerializeExample()
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(Employee));
            using (FileStream fs = new FileStream("employee.xml", FileMode.OpenOrCreate))
            {
                xmlSerializer.Serialize(fs, Employee.Employees()[0]);
            }

            XmlSerializer xmlSerializerList = new XmlSerializer(typeof(List<Employee>));
            using (FileStream fs = new FileStream("employeesList.xml", FileMode.OpenOrCreate))
            {
                xmlSerializerList.Serialize(fs, Employee.Employees());
            }

        }

        public static void XmlLinqExample()
        {
            Employee employee = Employee.Employees()[0];

            XDocument doc = new();
            XElement root = new(nameof(employee));

            XAttribute gender = new(
                nameof(employee.Gender),
                Gender.GetName(typeof(Gender), employee.Gender));
            root.Add(gender);

            XElement name = new(nameof(employee.Name), employee.Name);
            root.Add(name);
            root.Add(new XElement(nameof(employee.BirthDate), employee.BirthDate.ToShortDateString()));
            root.Add(new XElement(nameof(employee.Position), employee.Position));
            root.Add(new XElement(nameof(employee.Salary), employee.Salary));
            doc.Add(root);
            doc.Save("employeeLinq.xml");
        }
    }
}
