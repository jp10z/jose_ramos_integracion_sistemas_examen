subprojects {
    apply(plugin = "java")

    repositories { mavenCentral() }

    extensions.configure<JavaPluginExtension> {
        toolchain { languageVersion = JavaLanguageVersion.of(21) }
    }

    tasks.withType<JavaCompile>().configureEach { options.encoding = "UTF-8" }

    plugins.withId("application") {
        tasks.named<CreateStartScripts>("startScripts") {
            doLast {
                val bat = windowsScript
                bat.writeText(
                    bat.readText().replace(Regex("set CLASSPATH=.*"), "set CLASSPATH=%APP_HOME%\\\\lib\\\\*")
                )
            }
        }
    }
}
