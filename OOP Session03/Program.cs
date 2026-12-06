#region Quistion 1
//Q1  Overloading, Overriding, and Binding 
//a)  What is the difference between Method Overloading and Method Overriding? 
//b)  What is the difference between Static Binding and Dynamic Binding?

// a) 1.Method Overloading : هو عمل أكثر من دالة بنفس الاسم داخل نفس الClass، ولكن باختلاف عدد أو نوع الParameters.

//2.Method Overriding : هو أن يقوم الChild Class بإعادة كتابة دالة موجودة في الـ Parent Class وتغيير طريقة تنفيذها.

//b) 1. Static Binding : هو تحديد الدالة التي سيتم تنفيذها أثناء مرحلة Compile Time (وقت الترجمة).

//2.Dynamic Binding : هو تحديد الدالة التي سيتم تنفيذها أثناء مرحلة Runtime (وقت تشغيل البرنامج).

#endregion

#region Quistion 2
//Q2  Sealed Classes and Methods 
//a)  What is the purpose of the sealed keyword when applied to a class?
//b)  What is the difference between a sealed class and a sealed method?
//c)  Can a sealed method be overridden? Why?

//a) sealed بتستخدم ليكون هذا اخر كلاس او ميثود لا يمكن الوراثه منه
//b) sealed class بتستخدم ليكون هذا اخر كلاس لا يمكن الوراثه منه
//   sealed method يمنع over ride للميثود دي 
//c لا، لا يمكن عمل Override للـ Sealed Method مرة أخرى؛ لأن كلمة sealed تمنع الكلاسات الأبناء من إعادة تغيير تنفيذ الدالة.

#endregion