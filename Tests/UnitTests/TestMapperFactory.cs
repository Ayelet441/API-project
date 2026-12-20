using API_hm_3;
using AutoMapper;

namespace UnitTests
{
    // Uses the real AutoMapping profile, so controller tests also check the mappings.
    public static class TestMapperFactory
    {
        private static readonly Lazy<IMapper> _mapper = new(() =>
            new MapperConfiguration(configuration => configuration.AddProfile<AutoMapping>()).CreateMapper());

        public static IMapper Create() => _mapper.Value;
    }
}
