package com.precisatecnologia.osuberlandia;

import com.precisatecnologia.osuberlandia.R;

import android.annotation.SuppressLint;
import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.net.ConnectivityManager;
import android.net.NetworkInfo;
import android.os.Bundle;
import android.view.Menu;
import android.view.MenuItem;
import android.webkit.WebChromeClient;
import android.webkit.WebView;
import android.webkit.WebViewClient;
import android.widget.Toast;

@SuppressLint("SetJavaScriptEnabled")
public class MainActivity extends Activity {

	private Activity activity;

	@Override
	protected void onCreate(Bundle savedInstanceState) {
		super.onCreate(savedInstanceState);
		setContentView(R.layout.activity_main);
		activity = this; 
		try {
			
			if (!isOnline())
			{
				Toast.makeText(getApplicationContext(),"Sem conexão com a internet.", Toast.LENGTH_SHORT).show();
				return;
			}

			WebView myWebView = (WebView) findViewById(R.id.webViewPrincipal);
        
			myWebView.getSettings().setJavaScriptEnabled(true);
			myWebView.getSettings().setDomStorageEnabled(true);
		    myWebView.setWebViewClient(new WebViewClient() {
        	    @Override
		        public boolean shouldOverrideUrlLoading(WebView view, String url) {
		            return false;
		        }
        	    

		    });
        
			myWebView.setWebChromeClient(new WebChromeClient() {
		        public void onProgressChanged(WebView view, int progress) {
		        	activity.setProgress(progress * 1000);
		        }
		    });
			
			myWebView.loadUrl(getString(R.string.endereco_site));
						
		} catch (Exception e) {
			Toast.makeText(getApplicationContext(),"Nao foi possivel abrir a pagina", Toast.LENGTH_SHORT).show();
		}
		
	}

	@Override
	public boolean onCreateOptionsMenu(Menu menu) {
		// Inflate the menu; this adds items to the action bar if it is present.
		getMenuInflater().inflate(R.menu.main, menu);
		return true;
	}

	@Override
	public boolean onOptionsItemSelected(MenuItem item) {
		// Handle action bar item clicks here. The action bar will
		// automatically handle clicks on the Home/Up button, so long
		// as you specify a parent activity in AndroidManifest.xml.
		int id = item.getItemId();
		WebView myWebView = (WebView) findViewById(R.id.webViewPrincipal);		
		
		if (id == R.id.action_atualizar) {
			myWebView.reload();
			return true;
		}
		
		if (id == R.id.action_voltar) {
			myWebView.goBack();
			return true;
		}
		
		if (id == R.id.action_sair) {
			Intent intent = new Intent(Intent.ACTION_MAIN);
			intent.addCategory(Intent.CATEGORY_HOME);
			intent.setFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
			startActivity(intent);
			return true;
		}
		
		return super.onOptionsItemSelected(item);
	}
	
	public boolean isOnline() {
		Context ct = getApplicationContext();
	    ConnectivityManager cm =
	        (ConnectivityManager) getSystemService(ct.CONNECTIVITY_SERVICE);
	    NetworkInfo netInfo = cm.getActiveNetworkInfo();
	    if (netInfo != null && netInfo.isConnectedOrConnecting()) {
	        return true;
	    }
	    return false;
	}
	
	@Override
	public void onBackPressed() {
		WebView myWebView = (WebView) findViewById(R.id.webViewPrincipal);
	    if ( myWebView.canGoBack()) {
	        myWebView.goBack();
	    } else {
	        this.finish();
	    }
	}
}
