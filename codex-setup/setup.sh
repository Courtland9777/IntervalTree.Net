mkdir -p codex-setup
cat > codex-setup/setup.sh <<'SCRIPT'
#!/bin/bash
set -euo pipefail
# Install .NET 8 SDK into $HOME/.dotnet – use the scripted installer recommended by Microsoft
DOTNET_VERSION=8.0.204
sudo apt-get update
sudo apt-get install -y zlib1g ca-certificates libc6 libgcc-s1 libicu74 libssl3 libstdc++6 libunwind8 wget
wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
chmod +x ./dotnet-install.sh
./dotnet-install.sh --version $DOTNET_VERSION --install-dir $HOME/.dotnet
rm -f dotnet-install.sh
echo 'export DOTNET_ROOT=$HOME/.dotnet' >> /root/.bashrc
echo 'export PATH=$HOME/.dotnet:$PATH' >> /root/.bashrc
SCRIPT
chmod +x codex-setup/setup.sh
