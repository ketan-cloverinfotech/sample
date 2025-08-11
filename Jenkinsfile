pipeline {
  agent { label 'windows' } // Run on a Windows agent (can be your AWS IIS box)

  parameters {
    string(name: 'GIT_BRANCH', defaultValue: 'main', description: 'Branch to build')
    string(name: 'IIS_SERVER', defaultValue: 'ec2-xx-xx-xx-xx.compute.amazonaws.com', description: 'IIS server DNS or IP')
    string(name: 'IIS_SITE',   defaultValue: 'HelloWorldSite', description: 'IIS Site name')
    credentials(name: 'IIS_CREDS', defaultValue: 'iis-creds', description: 'Jenkins Username/Password creds for IIS web deploy')
  }

  environment {
    PUBLISH_DIR = 'publish'
    APP_ZIP     = 'app.zip'
  }

  stages {
    stage('Checkout') {
      steps {
        checkout([$class: 'GitSCM',
          branches: [[name: "*/${params.GIT_BRANCH}"]],
          userRemoteConfigs: [[url: env.GIT_URL ?: 'https://github.com/your-org/your-repo.git']]
        ])
      }
    }

    stage('Build') {
      steps {
        bat 'dotnet --info'
        bat 'dotnet restore'
        bat "dotnet publish -c Release -o %PUBLISH_DIR%"
      }
    }

    stage('Package') {
      steps {
        bat 'powershell -NoProfile -Command "Compress-Archive -Path %PUBLISH_DIR%\\* -DestinationPath %APP_ZIP% -Force"'
        archiveArtifacts artifacts: '%APP_ZIP%', fingerprint: true
      }
    }

    stage('Deploy to IIS') {
      steps {
        withCredentials([usernamePassword(credentialsId: params.IIS_CREDS, usernameVariable: 'IIS_USER', passwordVariable: 'IIS_PASS')]) {
          bat """
          "C:\\Program Files\\IIS\\Microsoft Web Deploy V3\\msdeploy.exe" ^
            -source:package="%APP_ZIP%" ^
            -dest:auto,ComputerName="https://${params.IIS_SERVER}:8172/msdeploy.axd?site=${params.IIS_SITE}",UserName="%IIS_USER%",Password="%IIS_PASS%",AuthType="Basic" ^
            -allowUntrusted ^
            -verb:sync
          """
        }
      }
    }
  }

  post {
    success { echo 'Deployed successfully to IIS 🎉' }
    failure { echo 'Deployment failed. Check logs.' }
  }
}
