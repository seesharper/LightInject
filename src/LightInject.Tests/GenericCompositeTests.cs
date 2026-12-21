namespace LightInject.Tests
{
    using System.Collections.Generic;
    using LightInject;
    using Xunit;

    public class GenericCompositeTests : TestBase
    {
        [Fact]
        public void GetInstance_ContravariantGenericComposite_DoesNotStackOverflow()
        {
            using (var container = CreateContainer())
            {
                container.Register<Foo467>();
                container.Register<FooBar467>();
                container.Register<Bar467>();

                container.Register<IFoo467<A467>, Composite467<A467>>();
                container.Register<IFoo467<B467>, Composite467<B467>>();

                container.GetInstance<IFoo467<A467>>();
                var instance = container.GetInstance<IFoo467<B467>>();

                Assert.NotNull(instance);
            }
        }

        public interface A467
        {
        }

        public interface B467 : A467
        {
        }

        public interface IFoo467<in T>
        {
        }

        public class Foo467 : IFoo467<A467>
        {
        }

        public class FooBar467 : IFoo467<A467>
        {
        }

        public class Bar467 : IFoo467<B467>
        {
        }

        public class Composite467<T> : IFoo467<T>
        {
            public Composite467(IEnumerable<IFoo467<T>> foos)
            {
            }
        }
    }
}
