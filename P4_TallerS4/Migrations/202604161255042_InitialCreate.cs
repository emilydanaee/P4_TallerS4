namespace P4_TallerS4.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Estudiantes",
                c => new
                    {
                        idEstudiante = c.Int(nullable: false, identity: true),
                        nombreEstudiante = c.String(nullable: false),
                        apellidoEstudiante = c.String(),
                        carreraEstudiante = c.String(),
                    })
                .PrimaryKey(t => t.idEstudiante);
            
            CreateTable(
                "dbo.Universidads",
                c => new
                    {
                        idUniversidad = c.Int(nullable: false, identity: true),
                        nombreUniversidad = c.String(nullable: false),
                        tipoUniversidad = c.String(),
                    })
                .PrimaryKey(t => t.idUniversidad);
            
            CreateTable(
                "dbo.UniversidadEstudiantes",
                c => new
                    {
                        Universidad_idUniversidad = c.Int(nullable: false),
                        Estudiante_idEstudiante = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Universidad_idUniversidad, t.Estudiante_idEstudiante })
                .ForeignKey("dbo.Universidads", t => t.Universidad_idUniversidad, cascadeDelete: true)
                .ForeignKey("dbo.Estudiantes", t => t.Estudiante_idEstudiante, cascadeDelete: true)
                .Index(t => t.Universidad_idUniversidad)
                .Index(t => t.Estudiante_idEstudiante);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.UniversidadEstudiantes", "Estudiante_idEstudiante", "dbo.Estudiantes");
            DropForeignKey("dbo.UniversidadEstudiantes", "Universidad_idUniversidad", "dbo.Universidads");
            DropIndex("dbo.UniversidadEstudiantes", new[] { "Estudiante_idEstudiante" });
            DropIndex("dbo.UniversidadEstudiantes", new[] { "Universidad_idUniversidad" });
            DropTable("dbo.UniversidadEstudiantes");
            DropTable("dbo.Universidads");
            DropTable("dbo.Estudiantes");
        }
    }
}
