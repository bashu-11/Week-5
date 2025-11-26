OutputDevice d = new OutputDevice();
d.Show("Hello");
d.Show(123);
d.Show("Repeat", 2);

Instructor i1 = new NepaliInstructor();
Instructor i2 = new EnglishInstructor();

i1.Teach();
i2.Teach();