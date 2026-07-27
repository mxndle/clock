namespace HelloWorldApi.Dto
{
    public class RightDto
    {
        public int Id { get; set; }
        public bool CanEdit { get ; set; }
        public bool CanDelete { get ; set; }

        public bool CanCreate { get ; set; }
        public bool CanExecute { get ; set; }
        public int IdUser { get ; set; }
        public int IdProgramm { get ; set; }

    }
}
