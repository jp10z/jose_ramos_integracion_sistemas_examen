plugins { application }

dependencies {
    implementation(project(":comun"))
}

application {
    mainClass = "cl.aukangym.integracion.agenda.AdapterAgendaApp"
    applicationDefaultJvmArgs = listOf("-Dfile.encoding=UTF-8")
}
